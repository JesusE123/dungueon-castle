using Godot;

public partial class ExecutionerBoss : CharacterBody2D
{
	[Export] public float Speed = 100f;
	[Export] public float DetectionRadius = 250f;
	[Export] public float AttackRange = 70f;
	[Export] public float AttackCooldown = 1.2f;
	[Export] public float TeleportCooldown = 4f;

	private AnimatedSprite2D _animatedSprite;
	private Area2D _detectionArea;
	private Player _player;
	private Health _health;
	private bool _playerDetected;
	private bool _isAttacking;
	private bool _isTeleporting;
	private bool _isSummoning;
	private bool _isDead;
	private float _attackCooldownTimer;
	private float _teleportCooldownTimer;
	private PackedScene _keyScene;
	private PackedScene _powerPopupScene;
	private PackedScene _summonOrbScene;
	private Ability _armaduraNegra;
	private bool _hasSummoned;

	public override void _Ready()
	{
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_detectionArea = GetNode<Area2D>("DetectionRange");
		_health = GetNode<Health>("Health");

		var shape = _detectionArea.GetNode<CollisionShape2D>("CollisionShape2D");
		if (shape.Shape is CircleShape2D circle)
			circle.Radius = DetectionRadius;

		_detectionArea.BodyEntered += OnBodyEntered;
		_detectionArea.BodyExited += OnBodyExited;
		_animatedSprite.AnimationFinished += OnAnimationFinished;
		_health.Died += OnDied;

		_health.Connect(Health.SignalName.HealthChanged, Callable.From((int current, int max) =>
		{
			GetNode<EnemyHealthBar>("EnemyHealthBar").SetHealthRatio((float)current / max);
			if (current > 0)
			{
				if (!_hasSummoned && current <= max / 2)
				{
					_hasSummoned = true;
					_isSummoning = true;
					_animatedSprite.Play("summon");
				}

				var orig = _animatedSprite.Modulate;
				_animatedSprite.Modulate = new Color(2, 2, 2);
				var tween = CreateTween();
				tween.TweenProperty(_animatedSprite, "modulate", orig, 0.1f);
			}
		}));

		_keyScene = ResourceLoader.Load<PackedScene>("res://Scenes/Key.tscn");
		_powerPopupScene = ResourceLoader.Load<PackedScene>("res://Scenes/PowerPopup.tscn");
		_summonOrbScene = ResourceLoader.Load<PackedScene>("res://Scenes/SummonOrb.tscn");
		_armaduraNegra = ResourceLoader.Load<Ability>("res://Resources/ArmaduraNegra.tres");

		_animatedSprite.Play("idle");
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_isDead)
			return;

		Vector2 velocity = Velocity;
		velocity.Y += GetGravity().Y * (float)delta;

		if (_attackCooldownTimer > 0)
			_attackCooldownTimer -= (float)delta;
		if (_teleportCooldownTimer > 0)
			_teleportCooldownTimer -= (float)delta;

		if (_isSummoning && _animatedSprite.Animation != "summon")
			_isSummoning = false;

		if (_isAttacking || _isTeleporting || _isSummoning)
		{
			velocity.X = 0;
		}
		else if (_playerDetected && _player != null && IsInstanceValid(_player))
		{
			Vector2 dir = (_player.GlobalPosition - GlobalPosition).Normalized();
			velocity.X = dir.X * Speed;
			_animatedSprite.FlipH = dir.X < 0;

			if (!_isAttacking && !_isTeleporting)
			{
				float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);

				if (_teleportCooldownTimer <= 0)
				{
					_isTeleporting = true;
					velocity.X = 0;
					_animatedSprite.Play("skill1");
				}
				else if (dist <= AttackRange && _attackCooldownTimer <= 0)
				{
					_isAttacking = true;
					velocity.X = 0;
					_animatedSprite.Play("attack");
				}
				else
				{
					_animatedSprite.Play("idle");
				}
			}
		}
		else
		{
			velocity.X = 0;
			if (!_isTeleporting)
				_animatedSprite.Play("idle");
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	private void OnAnimationFinished()
	{
		if (_isDead)
		{
			SpawnKey();
			QueueFree();
			return;
		}

		if (_animatedSprite.Animation == "death")
		{
			_isDead = true;
			return;
		}

		if (_animatedSprite.Animation == "attack")
		{
			_isAttacking = false;
			_attackCooldownTimer = AttackCooldown;

			if (_player != null && IsInstanceValid(_player) &&
				GlobalPosition.DistanceTo(_player.GlobalPosition) <= AttackRange)
			{
				_player.GetNode<Health>("Health").TakeDamage(1);
			}

			_animatedSprite.Play("idle");
			return;
		}

		if (_animatedSprite.Animation == "summon")
		{
			_isSummoning = false;
			Speed *= 1.5f;

			if (_summonOrbScene != null)
			{
				int orbCount = 3;
				for (int i = 0; i < orbCount; i++)
				{
					float angle = Mathf.Pi * 2 / orbCount * i;
					var orb = _summonOrbScene.Instantiate<SummonOrb>();
					orb.Initialize(this, angle);
					GetParent().AddChild(orb);
				}
			}

			_animatedSprite.Play("idle");
			return;
		}

		if (_animatedSprite.Animation == "skill1")
		{
			_isTeleporting = false;
			_teleportCooldownTimer = TeleportCooldown;

			if (_player != null && IsInstanceValid(_player))
			{
				Vector2 offset = new Vector2(
					(float)GD.RandRange(-120, 120),
					(float)GD.RandRange(-40, 40)
				);
				GlobalPosition = _player.GlobalPosition + offset;

				if (GlobalPosition.Y < _player.GlobalPosition.Y - 80)
					GlobalPosition = new Vector2(GlobalPosition.X, _player.GlobalPosition.Y - 80);

				float minDist = 60f;
				float actualDist = GlobalPosition.DistanceTo(_player.GlobalPosition);
				if (actualDist < minDist)
				{
					Vector2 awayDir = (GlobalPosition - _player.GlobalPosition).Normalized();
					if (awayDir == Vector2.Zero)
						awayDir = Vector2.Right;
					GlobalPosition = _player.GlobalPosition + awayDir * minDist;
				}

				var spaceState = GetWorld2D().DirectSpaceState;
				var query = new PhysicsRayQueryParameters2D
				{
					From = GlobalPosition + Vector2.Up * 80,
					To = GlobalPosition + Vector2.Down * 120,
					CollisionMask = 1
				};
				var result = spaceState.IntersectRay(query);
				if (result.Count > 0)
				{
					float groundY = result["position"].AsVector2().Y;
					if (groundY < GlobalPosition.Y)
						GlobalPosition = new Vector2(GlobalPosition.X, groundY - 30);
				}

				_animatedSprite.FlipH = _player.GlobalPosition.X < GlobalPosition.X;

				_animatedSprite.Play("attack");
				_isAttacking = true;
			}
			else
			{
				_animatedSprite.Play("idle");
			}
		}
	}

	private void SpawnKey()
	{
		if (_armaduraNegra == null)
			return;

		var key = _keyScene.Instantiate<Key>();
		key.Position = new Vector2(GlobalPosition.X, GlobalPosition.Y - 32);
		GetParent().AddChild(key);

		var popup = _powerPopupScene.Instantiate<CanvasLayer>();
		popup.GetNode<Label>("VBoxContainer/Subtitle").Text = _armaduraNegra.AbilityName;
		popup.GetNode<Label>("VBoxContainer/Desc").Text = _armaduraNegra.Description +
			"\n\nPresiona TAB para cambiar de poder";
		GetTree().Root.AddChild(popup);

		var player = GetNodeOrNull<Player>("../Player");
		if (player != null)
			player.UnlockAbility(_armaduraNegra);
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
		_animatedSprite.Play("death");
	}
}
