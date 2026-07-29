using Godot;

public partial class NighBoneBoss : CharacterBody2D
{
	[Export] public float Speed = 120f;
	[Export] public float DetectionRadius = 250f;
	[Export] public float MeleeRange = 70f;
	[Export] public float SpecialRange = 300f;
	[Export] public float AttackCooldown = 2f;
	[Export] public float JumpVelocity = -350f;
	[Export] public float ChargeSpeedMultiplier = 2f;
	[Export] public float ChargeDuration = 1f;

	private AnimatedSprite2D _animatedSprite;
	private Area2D _detectionArea;
	private RayCast2D _wallRay;
	private Player _player;
	private bool _playerDetected;
	private bool _isAttacking;
	private bool _takingDamage;
	private bool _isCharging;
	private bool _enraged;
	private bool _doubleAttackNext;
	private float _attackCooldownTimer;
	private float _chargeTimer;
	private int _attackCount;
	private bool _isDead;
	private PackedScene _keyScene;
	private PackedScene _powerPopupScene;
	private bool _dialogShown;
	private Ability _boneBurnAbility;
	private float _lastGroundY;
	private float _floorOffset;
	private float _specialCooldown;
	private PackedScene _fallingSwordScene;

	public override void _Ready()
	{
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_animatedSprite.FlipH = true;
		_detectionArea = GetNode<Area2D>("DetectionRange");
		_wallRay = GetNode<RayCast2D>("WallRay");

		var shape = _detectionArea.GetNode<CollisionShape2D>("CollisionShape2D");
		if (shape.Shape is CircleShape2D circle)
			circle.Radius = DetectionRadius;

		_detectionArea.BodyEntered += OnBodyEntered;
		_detectionArea.BodyExited += OnBodyExited;
		_animatedSprite.AnimationFinished += OnAnimationFinished;

		_keyScene = ResourceLoader.Load<PackedScene>("res://Scenes/Key.tscn");
		_powerPopupScene = ResourceLoader.Load<PackedScene>("res://Scenes/PowerPopup.tscn");
		_boneBurnAbility = ResourceLoader.Load<Ability>("res://Resources/BoneBurn.tres");
		_fallingSwordScene = ResourceLoader.Load<PackedScene>("res://Scenes/FallingSword.tscn");

		var health = GetNode<Health>("Health");
		health.Died += OnDied;

		var healthBar = GetNode<EnemyHealthBar>("EnemyHealthBar");

		var collisionShape = GetNode<CollisionShape2D>("CollisionShape2D");
		if (collisionShape.Shape is CapsuleShape2D capsule)
			_floorOffset = collisionShape.Position.Y + capsule.Height / 2 + capsule.Radius;
		_lastGroundY = GlobalPosition.Y + _floorOffset;

		health.Connect(Health.SignalName.HealthChanged, Callable.From((int current, int max) =>
		{
			healthBar.SetHealthRatio((float)current / max);

			if (!_enraged && current <= max / 2)
			{
				_enraged = true;
				Speed *= 1.5f;
				AttackCooldown = 1.5f;
			}

			if (current > 0)
			{
				if (_player == null)
					_player = GetNodeOrNull<Player>("../Player");
				_playerDetected = true;

				_isAttacking = false;
				_isCharging = false;
				_takingDamage = true;
				_animatedSprite.Play("damage");
			}
		}));
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_isDead)
			return;

		Vector2 velocity = Velocity;
		velocity.Y += GetGravity().Y * (float)delta;

		if (_attackCooldownTimer > 0)
			_attackCooldownTimer -= (float)delta;

		if (_isCharging)
		{
			_chargeTimer -= (float)delta;
			if (_chargeTimer <= 0)
				_isCharging = false;

			velocity.X = (_animatedSprite.FlipH ? -Speed : Speed) * ChargeSpeedMultiplier;

			_wallRay.ForceRaycastUpdate();
			if (_wallRay.IsColliding())
				_isCharging = false;

			Velocity = velocity;
			MoveAndSlide();

			if (_player != null && IsInstanceValid(_player))
			{
				float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);
				if (dist <= MeleeRange + 30f)
				{
					_player.GetNode<Health>("Health").TakeDamage(1);
				}
			}
			return;
		}

		if (_isAttacking)
		{
			velocity.X = 0;
		}
		else
		{
			if (_playerDetected && _player != null && IsInstanceValid(_player))
			{
				Vector2 dir = (_player.GlobalPosition - GlobalPosition).Normalized();
				velocity.X = dir.X * Speed;

				if (!_takingDamage)
				{
					_animatedSprite.FlipH = dir.X < 0;
					_animatedSprite.Play("walk");
				}

				float dy = _player.GlobalPosition.Y - GlobalPosition.Y;
				if (dy < -40 && IsOnFloor())
				{
					velocity.Y = JumpVelocity;

					_wallRay.TargetPosition = new Vector2(dir.X > 0 ? 60 : -60, 0);
					_wallRay.ForceRaycastUpdate();
					if (_wallRay.IsColliding() && IsOnFloor())
						velocity.Y = JumpVelocity;
				}
			}
			else
			{
				velocity.X = 0;
				if (!_takingDamage)
					_animatedSprite.Play("idle");
			}
		}

		Velocity = velocity;
		MoveAndSlide();

		if (IsOnFloor())
			_lastGroundY = GlobalPosition.Y + _floorOffset;

		if (_specialCooldown > 0)
			_specialCooldown -= (float)delta;

		if (!_isAttacking && !_takingDamage && !_isCharging && _attackCooldownTimer <= 0 && _playerDetected && _player != null && IsInstanceValid(_player))
		{
			float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);
			if (dist <= MeleeRange)
			{
				_isAttacking = true;
				_animatedSprite.Play("attack");
			}
			else if (dist <= SpecialRange && _specialCooldown <= 0)
			{
				SpawnFallingSwords();
				_specialCooldown = 5f;
				_attackCooldownTimer = AttackCooldown;
			}
		}
	}

	private void OnAnimationFinished()
	{
		if (_animatedSprite.Animation == "death")
		{
			var popup = _powerPopupScene.Instantiate<CanvasLayer>();
			GetTree().Root.AddChild(popup);

			var key = _keyScene.Instantiate<Area2D>();

			var space = GetWorld2D().DirectSpaceState;
			var ray = PhysicsRayQueryParameters2D.Create(
				GlobalPosition, GlobalPosition + new Vector2(0, 500), 1);
			var hit = space.IntersectRay(ray);
			Vector2 floorPos;
			if (hit.TryGetValue("position", out var posVar))
				floorPos = posVar.AsVector2();
			else
				floorPos = new Vector2(GlobalPosition.X, _lastGroundY);
			key.Position = floorPos + new Vector2(0, -32);

			GetParent().AddChild(key);
			QueueFree();
			return;
		}

		if (_animatedSprite.Animation == "damage")
		{
			_takingDamage = false;
			return;
		}

		if (_player != null && IsInstanceValid(_player))
		{
			float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);
			if (dist <= MeleeRange + 20f)
			{
				_player.GetNode<Health>("Health").TakeDamage(1);
			}
		}

		_attackCount++;

		if (_enraged && _attackCount % 4 == 0 && _playerDetected && _player != null && IsInstanceValid(_player))
		{
			_isCharging = true;
			_chargeTimer = ChargeDuration;
			_attackCooldownTimer = 0;
		}
		else if (_enraged && _doubleAttackNext)
		{
			_doubleAttackNext = false;
			_isAttacking = true;
			_animatedSprite.Play("attack");
			return;
		}
		else if (_enraged && _attackCount % 3 == 0)
		{
			_doubleAttackNext = true;
		}

		_isAttacking = false;
		_attackCooldownTimer = _isCharging ? 0 : AttackCooldown;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			_player = player;
			_playerDetected = true;

			if (!_dialogShown)
			{
				_dialogShown = true;

				var panel = new Panel();
				panel.Position = new Vector2(-200, -140);
				panel.CustomMinimumSize = new Vector2(400, 70);
				panel.Modulate = new Color(1, 1, 1, 0.9f);
				AddChild(panel);

				var label = new Label();
				label.Position = Vector2.Zero;
				label.CustomMinimumSize = new Vector2(400, 70);
				label.Text = "¿Quién osa a molestar mi descanso?\nConocerás el poder de mi espada maldita...";
				label.HorizontalAlignment = HorizontalAlignment.Center;
				label.VerticalAlignment = VerticalAlignment.Center;
				label.AddThemeFontSizeOverride("font_size", 14);
				label.AddThemeColorOverride("font_color", new Color(0.8f, 0.2f, 0.2f));
				panel.AddChild(label);

				var tween = CreateTween();
				tween.TweenInterval(4.0);
				tween.TweenProperty(panel, "modulate", Colors.Transparent, 0.5f);
				tween.TweenCallback(Callable.From(panel.QueueFree));
			}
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
		_takingDamage = false;
		_isCharging = false;
		GetNode<CollisionShape2D>("CollisionShape2D").Disabled = true;
		GetNode<Area2D>("DetectionRange").Monitoring = false;

		var player = GetNodeOrNull<Player>("../Player");
		if (player != null)
			player.UnlockAbility(_boneBurnAbility);

		ShowDeathDialog();

		_animatedSprite.SpeedScale = 0.5f;
		_animatedSprite.Play("death");
	}

	private void ShowDeathDialog()
	{
		var panel = new Panel();
		panel.Position = new Vector2(-200, -140);
		panel.CustomMinimumSize = new Vector2(400, 70);
		panel.Modulate = new Color(1, 1, 1, 0.9f);
		AddChild(panel);

		var label = new Label();
		label.Position = Vector2.Zero;
		label.CustomMinimumSize = new Vector2(400, 70);
		label.Text = "Pagarás caro, quedarás maldito por siempre...";
		label.HorizontalAlignment = HorizontalAlignment.Center;
		label.VerticalAlignment = VerticalAlignment.Center;
		label.AddThemeFontSizeOverride("font_size", 14);
		label.AddThemeColorOverride("font_color", new Color(0.8f, 0.2f, 0.2f));
		panel.AddChild(label);

		var tween = CreateTween();
		tween.TweenInterval(3.0);
		tween.TweenProperty(panel, "modulate", Colors.Transparent, 0.5f);
		tween.TweenCallback(Callable.From(panel.QueueFree));
	}

	private void SpawnFallingSwords()
	{
		if (_player == null || !IsInstanceValid(_player))
			return;

		var space = GetWorld2D().DirectSpaceState;

		for (int i = 0; i < 2; i++)
		{
			float offsetX = (float)(GD.Randi() % 201 - 100);
			float targetX = _player.GlobalPosition.X + offsetX;

			var ray = PhysicsRayQueryParameters2D.Create(
				new Vector2(targetX, -10), new Vector2(targetX, 500), 1);
			var hit = space.IntersectRay(ray);
			float groundY;
			if (hit.TryGetValue("position", out var posVar))
				groundY = posVar.AsVector2().Y;
			else
				groundY = _lastGroundY;

			var marker = new Sprite2D();
			var image = Image.Create(16, 16, false, Image.Format.Rgba8);
			image.Fill(Colors.Transparent);
			var center = new Vector2(8, 8);
			for (int x = 0; x < 16; x++)
				for (int y = 0; y < 16; y++)
					if (new Vector2(x, y).DistanceSquaredTo(center) <= 49)
						image.SetPixel(x, y, new Color(0, 0, 0, 0.6f));
			marker.Texture = ImageTexture.CreateFromImage(image);
			marker.Modulate = new Color(1, 1, 1, 0.8f);
			marker.Position = new Vector2(targetX, groundY);
			GetParent().AddChild(marker);

			var tween = CreateTween();
			tween.TweenInterval(1.0);
			tween.TweenProperty(marker, "modulate", Colors.Transparent, 0.3f);
			tween.TweenCallback(Callable.From(marker.QueueFree));

			var sword = _fallingSwordScene.Instantiate<FallingSword>();
			GetParent().AddChild(sword);
			sword.GlobalPosition = new Vector2(targetX, -200);
		}
	}
}
