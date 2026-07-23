using Godot;

public partial class GameOver : Control
{
    public override void _Ready()
    {
        GetNode<Button>("Button").Pressed += () => GetTree().ChangeSceneToFile("res://Scenes/Level1.tscn");
    }
}
