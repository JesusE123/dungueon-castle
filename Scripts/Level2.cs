using Godot;

public partial class Level2 : Node2D
{
	public override void _Ready()
	{
		foreach (var child in GetTree().Root.GetChildren())
		{
			if (child is ColorRect cr && cr.Color == Colors.Black)
			{
				var tween = CreateTween();
				tween.TweenProperty(cr, "modulate", Colors.Transparent, 1.0);
				tween.SetTrans(Tween.TransitionType.Sine);
				tween.TweenCallback(Callable.From(cr.QueueFree));
				break;
			}
		}
	}
}
