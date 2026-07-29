using Godot;
using System.Collections.Generic;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 120f;
	[Export] public float JumpVelocity = -300f;

	public bool HasKey { get; set; }
	public List<Ability> _abilities = new();
	public int _selectedAbilityIndex;

	private AnimatedSprite2D _animatedSprite;
	private bool _lastFlipH;
	private bool _isAttacking;
	private PackedScene _projectileScene;
	private bool _isDead;
	private bool _takingDamage;

	public void UnlockAbility(Ability ability)
	{
		_abilities.Add(ability);
		_selectedAbilityIndex = _abilities.Count - 1;
	}

	public void SelectAbility(int index)
	{
		if (index >= 0 && index < _abilities.Count)
		{
			_selectedAbilityIndex = index;
			var gs = GetNode<GameState>("/root/GameState");
			gs.SelectedAbilityIndex = index;
		}
	}

	public override void _Ready()
	{
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_animatedSprite.AnimationFinished += OnAnimationFinished;

		_projectileScene = ResourceLoader.Load<PackedScene>("res://Scenes/Projectile.tscn");

		var health = GetNode<Health>("Health");
		health.HealthChanged += OnHealthChanged;
		health.Died += OnDied;

		var camera = GetNode<Camera2D>("Camera2D");
		var tileMap = GetNodeOrNull<TileMapLayer>("../TileMapLayer");
		if (tileMap != null)
		{
			var usedRect = tileMap.GetUsedRect();
			var tileSize = tileMap.TileSet.TileSize;

			camera.LimitLeft = usedRect.Position.X * tileSize.X;
			camera.LimitTop = usedRect.Position.Y * tileSize.Y;
			camera.LimitRight = (usedRect.Position.X + usedRect.Size.X) * tileSize.X;
			camera.LimitBottom = (usedRect.Position.Y + usedRect.Size.Y) * tileSize.Y;
		}

		_abilities.Add(ResourceLoader.Load<Ability>("res://Resources/Normal.tres"));

		var gs = GetNode<GameState>("/root/GameState");
		if (gs.UnlockedAbilities.Count > 0)
		{
			_abilities = gs.UnlockedAbilities;
			_selectedAbilityIndex = gs.SelectedAbilityIndex;
		}
		else
		{
			gs.UnlockedAbilities = _abilities;
			gs.SelectedAbilityIndex = 0;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_isDead)
		{
			Velocity = Vector2.Zero;
			return;
		}

		Vector2 velocity = Velocity;

		velocity.Y += GetGravity().Y * (float)delta;

		float direction = Input.GetAxis("move_left", "move_right");

		if (!_isAttacking)
		{
			velocity.X = direction * Speed;
		}
		else
		{
			velocity.X = 0;
		}

		if (Input.IsActionJustPressed("jump") && IsOnFloor())
			velocity.Y = JumpVelocity;

		if (Input.IsActionJustPressed("attack") && !_isAttacking)
		{
			_isAttacking = true;
			_animatedSprite.Play("Attack");
			Vector2 mouseDir = (GetGlobalMousePosition() - GlobalPosition).Normalized();
			_lastFlipH = mouseDir.X < 0;
			_animatedSprite.FlipH = _lastFlipH;
		}

		Velocity = velocity;

		MoveAndSlide();

		if (!_isAttacking && !_takingDamage)
		{
			if (direction != 0)
				_animatedSprite.Play("Walk");
			else
				_animatedSprite.Play("Idle");
		}

		if (!_isAttacking && direction != 0)
			_lastFlipH = direction < 0;

		_animatedSprite.FlipH = _lastFlipH;
	}

	private void OnHealthChanged(int current, int max)
	{
		if (!_isDead && current > 0 && !_isAttacking)
		{
			_takingDamage = true;
			_animatedSprite.Play("damage");
		}
	}

	private void OnDied()
	{
		_isDead = true;
		GetNode<CollisionShape2D>("CollisionShape2D").Disabled = true;
		_animatedSprite.Play("death");

		var timer = new Timer();
		timer.WaitTime = 1.5;
		timer.OneShot = true;
		AddChild(timer);
		timer.Start();
		timer.Timeout += () => GetTree().ChangeSceneToFile("res://Scenes/GameOver.tscn");
	}

	private void OnAnimationFinished()
	{
		if (_animatedSprite.Animation == "death")
		{
			GetTree().ChangeSceneToFile("res://Scenes/GameOver.tscn");
			return;
		}

		if (_animatedSprite.Animation == "damage")
		{
			_takingDamage = false;
			return;
		}

		_isAttacking = false;
		_takingDamage = false;
		var projectile = _projectileScene.Instantiate<Projectile>();
		GetParent().AddChild(projectile);
		Vector2 dir = (GetGlobalMousePosition() - GlobalPosition).Normalized();
		projectile.GlobalPosition = GlobalPosition + dir * 30 + Vector2.Up * 10;
		projectile.SetAbility(_abilities[_selectedAbilityIndex]);
		projectile.SetIsFromPlayer(true);
		projectile.Initialize(dir);
	}
}
