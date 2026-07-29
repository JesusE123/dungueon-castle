using Godot;

public partial class FlyingDemoEnemy : BaseEnemy
{
	protected override string AnimIdle => "idle";
	protected override string AnimWalk => "fly";
	protected override string AnimAttack => "attack";
	protected override string AnimDeath => "death";
	protected override bool ApplyGravity => false;
	protected override bool FlipWhenPlayerLeft => false;
	protected override float GravityMultiplier => 0.15f;

	protected override void OnWallBlocked(ref Vector2 velocity)
	{
		velocity.Y = -120f;
	}

	protected override void AfterMoveAndSlide()
	{
		for (int i = 0; i < GetSlideCollisionCount(); i++)
		{
			var col = GetSlideCollision(i);
			if (col.GetCollider() is TileMapLayer)
			{
				var normal = col.GetNormal();
				if (normal.X != 0)
				{
					Velocity = new Vector2(Velocity.X, -60f);
					MoveAndSlide();
					break;
				}
				if (normal.Y < 0)
				{
					Velocity = new Vector2(Velocity.X, 60f);
					MoveAndSlide();
					break;
				}
			}
		}
	}

	protected override void ExecuteAttack()
	{
		if (_player == null || !IsInstanceValid(_player))
			return;

		var projectile = _projectileScene.Instantiate<Projectile>();
		GetParent().AddChild(projectile);
		Vector2 dir = (_player.GlobalPosition - GlobalPosition).Normalized();
		projectile.GlobalPosition = GlobalPosition + dir * 30 + Vector2.Up * 10;
		projectile.Initialize(dir);
		projectile.SetIsFromPlayer(false);
		projectile.SetColor(Colors.Red);
	}
}
