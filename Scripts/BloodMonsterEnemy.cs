using Godot;

public partial class BloodMonsterEnemy : BaseEnemy
{
	protected override string AnimIdle => "idle";
	protected override string AnimWalk => "walk";
	protected override string AnimAttack => "attack";
	protected override string AnimDeath => "death";

	protected override void ExecuteAttack()
	{
		if (_player == null || !IsInstanceValid(_player))
			return;

		float dist = GlobalPosition.DistanceTo(_player.GlobalPosition);
		if (dist <= AttackRange)
			_player.GetNode<Health>("Health").TakeDamage(1);
	}
}
