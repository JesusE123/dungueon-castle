using Godot;

public partial class PowerPopup : CanvasLayer
{
	public override void _Ready()
	{
		GetNode<Button>("VBoxContainer/ContinueButton").Pressed += OnContinue;
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("interact"))
			OnContinue();
	}

	private void OnContinue()
	{
		QueueFree();
	}
}
