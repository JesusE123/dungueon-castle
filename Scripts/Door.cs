using Godot;

public partial class Door : Area2D
{
	private bool _playerNear;
	private Player _player;
	private bool _transitioning;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;
	}

	public override void _Process(double delta)
	{
		if (!_playerNear || _player == null || _transitioning)
			return;

		if (Input.IsActionJustPressed("interact") && _player.HasKey)
			StartTransition();
	}

	private void StartTransition()
	{
		_transitioning = true;
		GetNode<Label>("Prompt").Hide();

		var overlay = new ColorRect();
		overlay.Color = Colors.Black;
		overlay.Modulate = Colors.Transparent;
		overlay.SetAnchorsPreset(Control.LayoutPreset.FullRect);
		overlay.MouseFilter = Control.MouseFilterEnum.Ignore;
		GetTree().Root.AddChild(overlay);

		var tween = CreateTween();
		tween.TweenProperty(overlay, "modulate", Colors.White, 1.0);
		tween.SetTrans(Tween.TransitionType.Sine);
		tween.TweenCallback(Callable.From(() =>
			GetTree().ChangeSceneToFile("res://Scenes/Level2.tscn")));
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
