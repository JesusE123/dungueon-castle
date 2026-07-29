using Godot;

public partial class Lava : Area2D
{
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		GetNode<AnimatedSprite2D>("AnimatedSprite2D").Play("idle");
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player || body is BaseEnemy)
		{
			var health = body.GetNode<Health>("Health");
			health.TakeDamage(health.CurrentHealth);
		}
	}
}
