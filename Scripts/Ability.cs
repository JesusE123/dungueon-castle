using Godot;

[GlobalClass]
public partial class Ability : Resource
{
	[Export] public string AbilityName { get; set; }
	[Export] public string Description { get; set; }
	[Export] public Color ProjectileColor { get; set; }
	[Export] public bool AppliesBurn { get; set; }
	[Export] public int DamagePerTick { get; set; }
	[Export] public float TickInterval { get; set; }
	[Export] public int TickCount { get; set; }
}
