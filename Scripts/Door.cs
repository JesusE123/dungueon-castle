using Godot;

public partial class Door : Area2D
{
	private bool _playerNear;
	private Player _player;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
	}

	public override void _Process(double delta)
	{
		if (!_playerNear || _player == null)
			return;

		if (Input.IsActionJustPressed("interact") && _player.HasKey)
			GetTree().ChangeSceneToFile("res://Scenes/Victory.tscn");
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player player)
		{
			_playerNear = true;
			_player = player;
			GetNode<Label>("Prompt").Show();
		}
	}

	private void OnBodyExited(Node2D body)
	{
		if (body is Player)
		{
			_playerNear = false;
			_player = null;
			GetNode<Label>("Prompt").Hide();
		}
	}
}
