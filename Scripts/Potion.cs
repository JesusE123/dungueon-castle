using Godot;

public partial class Potion : Area2D
{
    private float _time;
    private float _initialY;

    public override void _Ready()
    {
        _initialY = Position.Y;
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        _time += (float)delta * 2f;
        Position = new Vector2(Position.X, _initialY + Mathf.Sin(_time) * 4f);
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            player.GetNode<Health>("Health").Heal(1);
            QueueFree();
        }
    }
}
