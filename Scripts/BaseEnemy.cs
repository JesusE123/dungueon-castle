using Godot;

public abstract partial class BaseEnemy : CharacterBody2D
{
	protected abstract string AnimIdle { get; }
	protected abstract string AnimWalk { get; }
	protected abstract string AnimAttack { get; }
	protected abstract string AnimDeath { get; }

	protected virtual bool ApplyGravity => true;

	protected virtual bool FlipWhenPlayerLeft => true;

	protected virtual float GravityMultiplier => 1.0f;

	[Export] public float Speed = 80f;
	[Export] public float JumpVelocity = -300f;
	[Export] public float DetectionRadius = 180f;
	[Export] public float WallRayDistance = 60f;
	[Export] public float AttackRange = 150f;
	[Export] public float AttackCooldown = 1.5f;

	protected AnimatedSprite2D _animatedSprite;
	private Area2D _detectionArea;
	private RayCast2D _wallRay;
	protected Player _player;
	private bool _playerDetected;
	private bool _isAttacking;
	protected PackedScene _projectileScene;
	private float _attackCooldownTimer;
	private bool _isDead;

	public override void _Ready()
	{
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_animatedSprite.FlipH = FlipWhenPlayerLeft;
		_detectionArea = GetNode<Area2D>("DetectionRange");
		_wallRay = GetNode<RayCast2D>("WallRay");

		var shape = _detectionArea.GetNode<CollisionShape2D>("CollisionShape2D");
		if (shape.Shape is CircleShape2D circle)
			circle.Radius = DetectionRadius;

		_detectionArea.BodyEntered += OnBodyEntered;
		_detectionArea.BodyExited += OnBodyExited;
		_animatedSprite.AnimationFinished += OnAnimationFinished;

		_projectileScene = ResourceLoader.Load<PackedScene>("res://Scenes/Projectile.tscn");

		var health = GetNode<Health>("Health");
		health.Died += OnDied;

		var healthBar = GetNode<EnemyHealthBar>("EnemyHealthBar");
		health.Connect(Health.SignalName.HealthChanged, Callable.From((int current, int max) =>
		{
			healthBar.SetHealthRatio((float)current / max);
			if (current > 0)
			{
				if (!_playerDetected)
				{
					_player = GetNodeOrNull<Player>("../Player");
					if (_player != null)
						_playerDetected = true;
				}

				var orig = _animatedSprite.Modulate;
				Color flashColor = health.IsBurning ? new Color(0.05f, 0.05f, 0.05f) : new Color(2, 2, 2);
				_animatedSprite.Modulate = flashColor;
				var tween = CreateTween();
				tween.TweenProperty(_animatedSprite, "modulate", orig, 0.1f);
			}
		}));
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_isDead)
			return;

		Vector2 velocity = Velocity;
		if (ApplyGravity)
			velocity.Y += GetGravity().Y * (float)delta * GravityMultiplier;

		if (_attackCooldownTimer > 0)
			_attackCooldownTimer -= (float)delta;

		if (_isAttacking)
		{
			velocity.X = 0;
		}
		else if (_playerDetected && _player != null && IsInstanceValid(_player))
		{
			Vector2 dir = (_player.GlobalPosition - GlobalPosition).Normalized();
			velocity.X = dir.X * Speed;

			_animatedSprite.FlipH = FlipWhenPlayerLeft ? dir.X < 0 : dir.X > 0;
			_animatedSprite.Play(AnimWalk);

			float dirSign = dir.X > 0 ? 1 : -1;
			_wallRay.TargetPosition = new Vector2(WallRayDistance * dirSign, 0);
			_wallRay.ForceRaycastUpdate();

			if (_wallRay.IsColliding() && _wallRay.GetCollider() is TileMapLayer)
				OnWallBlocked(ref velocity);
		}
		else
		{
			velocity.X = 0;
			_animatedSprite.Play(AnimIdle);
		}

		Velocity = velocity;
		MoveAndSlide();
		AfterMoveAndSlide();

		if (!_isAttacking && _attackCooldownTimer <= 0 && _playerDetected && _player != null && IsInstanceValid(_player))
		{
			float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);
			if (dist <= AttackRange)
			{
				_isAttacking = true;
				_animatedSprite.Play(AnimAttack);
			}
		}
	}

	private void OnAnimationFinished()
	{
		if (_isDead)
		{
			QueueFree();
			return;
		}

		if (_animatedSprite.Animation == AnimDeath)
		{
			_isDead = true;
			return;
		}

		_isAttacking = false;
		_attackCooldownTimer = AttackCooldown;

		ExecuteAttack();
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			_player = player;
			_playerDetected = true;
		}
	}

	private void OnBodyExited(Node2D body)
	{
		if (body is Player)
		{
			_player = null;
			_playerDetected = false;
		}
	}

	private void OnDied()
	{
		_isDead = true;
		GetNode<CollisionShape2D>("CollisionShape2D").Disabled = true;
		GetNode<Area2D>("DetectionRange").Monitoring = false;
		_animatedSprite.Play(AnimDeath);
	}

	protected virtual void AfterMoveAndSlide() { }

	protected virtual void OnWallBlocked(ref Vector2 velocity)
	{
		if (IsOnFloor())
			velocity.Y = JumpVelocity;
	}

	protected virtual void ExecuteAttack()
	{
		if (_player == null || !IsInstanceValid(_player))
			return;

		var projectile = _projectileScene.Instantiate<Projectile>();
		GetParent().AddChild(projectile);
		Vector2 dir = (_player.GlobalPosition - GlobalPosition).Normalized();
		projectile.GlobalPosition = GlobalPosition + dir * 30 + Vector2.Up * 10;
		projectile.Initialize(dir);
		projectile.SetIsFromPlayer(false);
	}
}
