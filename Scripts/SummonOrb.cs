using Godot;

public partial class SummonOrb : Area2D
{
	private AnimatedSprite2D _animatedSprite;
	private Node2D _boss;
	private float _orbitAngle;
	private float _orbitRadius;

	public void Initialize(Node2D boss, float angle, float radius = 50f)
	{
		_boss = boss;
		_orbitAngle = angle;
		_orbitRadius = radius;
	}

	public override void _Ready()
	{
		_animatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_animatedSprite.AnimationFinished += OnAnimationFinished;
		_animatedSprite.Play("appear");
	}

	public override void _Process(double delta)
	{
		if (_boss == null || !IsInstanceValid(_boss))
		{
			QueueFree();
			return;
		}

		_orbitAngle += (float)delta * 1.5f;
		Vector2 offset = new Vector2(
			Mathf.Cos(_orbitAngle) * _orbitRadius,
			Mathf.Sin(_orbitAngle) * _orbitRadius * 0.5f
		);
		GlobalPosition = _boss.GlobalPosition + offset;
	}

	private void OnAnimationFinished()
	{
		if (_animatedSprite.Animation == "appear")
			_animatedSprite.Play("idle");
	}
}
