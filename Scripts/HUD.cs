using Godot;

public partial class HUD : CanvasLayer
{
	private ProgressBar _healthBar;
	private Player _player;

	public override void _Ready()
	{
		_healthBar = GetNode<ProgressBar>("HealthBar");

		_player = GetNodeOrNull<Player>("../Player");
		if (_player != null)
		{
			var health = _player.GetNode<Health>("Health");
			health.HealthChanged += OnHealthChanged;
			OnHealthChanged(health.CurrentHealth, health.MaxHealth);
		}
		else
		{
			GD.PrintErr("HUD: player not found");
		}
	}

	private void OnHealthChanged(int current, int max)
	{
		_healthBar.Value = (float)current / max;
	}
}
