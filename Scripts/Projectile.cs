using Godot;

public partial class Projectile : Area2D
{
	[Export] public float Speed = 375f;

	private Vector2 _direction;
	private Texture2D _circleTexture;
	private Color _projectileColor = Colors.Green;
	private bool _isFromPlayer;
	private Ability _ability;

	public void SetColor(Color color)
	{
		_projectileColor = color;
		GenerateTexture();
	}

	public void SetIsFromPlayer(bool value)
	{
		_isFromPlayer = value;
	}

	public void SetAbility(Ability ability)
	{
		_ability = ability;
		if (ability != null)
			SetColor(ability.ProjectileColor);
	}

	public void Initialize(Vector2 direction)
	{
		_direction = direction.Normalized();
	}

	private void GenerateTexture()
	{
		var image = Image.Create(16, 16, false, Image.Format.Rgba8);
		image.Fill(Colors.Transparent);
		var center = new Vector2(8, 8);
		for (int x = 0; x < 16; x++)
			for (int y = 0; y < 16; y++)
				if (new Vector2(x, y).DistanceSquaredTo(center) <= 49)
					image.SetPixel(x, y, _projectileColor);
		_circleTexture = ImageTexture.CreateFromImage(image);
		GetNode<Sprite2D>("Sprite2D").Texture = _circleTexture;
	}

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		GenerateTexture();

		var timer = new Timer();
		timer.WaitTime = 1.0;
		timer.OneShot = true;
		AddChild(timer);
		timer.Start();
		timer.Timeout += QueueFree;
	}

	public override void _PhysicsProcess(double delta)
	{
		GlobalPosition += _direction * Speed * (float)delta;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is TileMapLayer)
		{
			QueueFree();
			return;
		}

		if (_isFromPlayer && body is not Enemy && body is not NighBoneBoss)
			return;

		if (!_isFromPlayer && body is not Player)
			return;

		var health = body.GetNodeOrNull<Health>("Health");
		if (health != null)
		{
			health.TakeDamage(1);
			if (_ability != null && _ability.AppliesBurn)
				health.ApplyDamageOverTime(_ability.DamagePerTick, _ability.TickInterval, _ability.TickCount);
			QueueFree();
		}
	}
}
