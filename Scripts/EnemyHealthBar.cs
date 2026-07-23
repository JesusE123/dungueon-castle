using Godot;

public partial class EnemyHealthBar : Node2D
{
	private float _ratio = 1f;
	private const float BarWidth = 32;
	private const float BarHeight = 4;

	public void SetHealthRatio(float ratio)
	{
		_ratio = Mathf.Clamp(ratio, 0f, 1f);
		QueueRedraw();
	}

	public override void _Draw()
	{
		DrawRect(new Rect2(-BarWidth / 2, -32, BarWidth, BarHeight), Colors.Black);
		DrawRect(new Rect2(-BarWidth / 2, -32, BarWidth * _ratio, BarHeight), new Color(0.9f, 0.2f, 0.2f));
	}
}
