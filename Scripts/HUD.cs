using Godot;

public partial class HUD : CanvasLayer
{
	private ProgressBar _healthBar;

	public override void _Ready()
	{
		_healthBar = GetNode<ProgressBar>("HealthBar");

		var player = GetNodeOrNull<Player>("../Player");
		if (player != null)
		{
			var health = player.GetNode<Health>("Health");
			health.HealthChanged += OnHealthChanged;
			OnHealthChanged(health.CurrentHealth, health.MaxHealth);
			GD.Print("HUD connected to Player Health");
		}
		else
		{
			GD.PrintErr("HUD: player not found");
		}
	}

	private void OnHealthChanged(int current, int max)
	{
		GD.Print($"HUD OnHealthChanged called: {current}/{max}");
		_healthBar.Value = (float)current / max;
	}
}
