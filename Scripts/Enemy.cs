using Godot;

public partial class Enemy : BaseEnemy
{
	protected override string AnimIdle => "idle";
	protected override string AnimWalk => "run";
	protected override string AnimAttack => "attack";
	protected override string AnimDeath => "dead";
}
