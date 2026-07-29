using Godot;
using System.Collections.Generic;

public partial class GameState : Node
{
	public List<Ability> UnlockedAbilities { get; set; } = new();
	public int SelectedAbilityIndex { get; set; }
}
