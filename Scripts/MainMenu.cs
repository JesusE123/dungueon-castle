using Godot;

public partial class MainMenu : ColorRect
{
	public override void _Ready()
	{
		Modulate = Colors.Transparent;
		var tween = CreateTween();
		tween.TweenProperty(this, "modulate", Colors.White, 1.0);

		GetNode<Button>("CenterContainer/VBoxContainer/Jugar").Pressed += OnJugarPressed;
		GetNode<Button>("CenterContainer/VBoxContainer/Salir").Pressed += OnSalirPressed;
	}

	private void OnJugarPressed()
	{
		GetTree().ChangeSceneToFile("res://Scenes/Level1.tscn");
	}

	private void OnSalirPressed()
	{
		GetTree().Quit();
	}
}
