using Godot;

public partial class FallingSword : Area2D
{
	[Export] public float FallSpeed = 300f;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		var timer = GetTree().CreateTimer(5.0);
		timer.Timeout += QueueFree;
	}

	public override void _PhysicsProcess(double delta)
	{
		GlobalPosition += new Vector2(0, FallSpeed * (float)delta);
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is TileMapLayer)
		{
			SetPhysicsProcess(false);
			var timer = GetTree().CreateTimer(0.5);
			timer.Timeout += QueueFree;
		}
		else if (body is Player player)
		{
			player.GetNode<Health>("Health").TakeDamage(1);
			QueueFree();
		}
	}
}
