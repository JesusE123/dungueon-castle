using Godot;

public partial class Health : Node
{
	[Signal] public delegate void HealthChangedEventHandler(int currentHealth, int maxHealth);
	[Signal] public delegate void DiedEventHandler();

	[Export] public int MaxHealth = 3;
	private int _currentHealth;

	public int CurrentHealth => _currentHealth;

	public override void _Ready()
	{
		_currentHealth = MaxHealth;
	}

	public void TakeDamage(int amount)
	{
		_currentHealth = Mathf.Max(0, _currentHealth - amount);
		EmitSignal(SignalName.HealthChanged, _currentHealth, MaxHealth);
		if (_currentHealth <= 0)
			EmitSignal(SignalName.Died);
	}

	public void Heal(int amount)
	{
		_currentHealth = Mathf.Min(MaxHealth, _currentHealth + amount);
		EmitSignal(SignalName.HealthChanged, _currentHealth, MaxHealth);
	}
}
