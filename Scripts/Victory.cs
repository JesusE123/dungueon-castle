using Godot;

public partial class Victory : CanvasLayer
{
	public override void _Ready()
	{
		GetNode<Button>("VBoxContainer/MenuButton").Pressed += () =>
			GetTree().ChangeSceneToFile("res://Scenes/MainMenu.tscn");
	}
}
