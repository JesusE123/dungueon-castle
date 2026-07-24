using Godot;

public partial class AbilitySlots : CanvasLayer
{
	private VBoxContainer _container;
	private Player _player;
	private bool _isOpen;

	public override void _Ready()
	{
		_container = GetNode<VBoxContainer>("Panel/VBoxContainer");
		Visible = false;
		_player = GetNodeOrNull<Player>("../Player");
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("toggle_slots"))
		{
			if (_player == null || _player._abilities.Count == 0)
				return;

			_isOpen = !_isOpen;
			Visible = _isOpen;
			if (_isOpen)
				Rebuild();
			GetViewport().SetInputAsHandled();
		}

		if (_isOpen && @event.IsActionPressed("ui_cancel"))
		{
			_isOpen = false;
			Visible = false;
		}
	}

	private void Rebuild()
	{
		foreach (var child in _container.GetChildren())
			child.QueueFree();

		var title = new Label();
		title.Text = "Menú de habilidades";
		title.HorizontalAlignment = HorizontalAlignment.Center;
		title.CustomMinimumSize = new Vector2(300, 30);
		title.AddThemeFontSizeOverride("font_size", 16);
		title.Modulate = new Color(0.9f, 0.7f, 0.2f);
		_container.AddChild(title);

		for (int i = 0; i < _player._abilities.Count; i++)
		{
			int index = i;
			var ability = _player._abilities[i];
			var btn = new Button();
			btn.CustomMinimumSize = new Vector2(300, 40);
			btn.Text = $"  {ability.AbilityName}";
			if (index == _player._selectedAbilityIndex)
				btn.Modulate = new Color(0.5f, 0.3f, 0.8f);

			var desc = new Label();
			desc.Text = ability.Description;
			desc.AddThemeFontSizeOverride("font_size", 12);
			desc.Modulate = new Color(0.7f, 0.7f, 0.7f);
			desc.CustomMinimumSize = new Vector2(300, 20);

			var vbox = new VBoxContainer();
			vbox.AddChild(btn);
			vbox.AddChild(desc);
			_container.AddChild(vbox);

			btn.Pressed += () =>
			{
				_player.SelectAbility(index);
				_isOpen = false;
				Visible = false;
			};
		}
	}
}
