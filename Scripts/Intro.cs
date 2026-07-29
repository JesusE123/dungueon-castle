using Godot;

public partial class Intro : ColorRect
{
	private RichTextLabel _storyLabel;
	private Label _hintLabel;
	private AnimatedSprite2D _lavaBg;
	private ColorRect _overlay;
	private string[] _paragraphs;
	private int _currentIndex;
	private bool _textComplete;

	public override void _Ready()
	{
		_storyLabel = GetNode<RichTextLabel>("StoryText");
		_hintLabel = GetNode<Label>("HintLabel");
		_lavaBg = GetNode<AnimatedSprite2D>("LavaBg");
		_overlay = GetNode<ColorRect>("Overlay");

		_hintLabel.Modulate = new Color(1, 1, 1, 0);

		_paragraphs = new string[]
		{
			"En un reino olvidado, una llama negra surgió de las profundidades del castillo, otorgando poder a los jefes que lo custodiaban.",
			"Deberás derrotar a cada uno de ellos y a sus súbditos para obtener las llaves que abren las puertas del castillo.",
			"Solo apagando la llama negra podrás liberar el reino de su oscuridad.",
			"Tu viaje comienza ahora..."
		};

		var lavaTween = CreateTween();
		lavaTween.TweenProperty(_lavaBg, "modulate", new Color(1, 1, 1, 0.35f), 2.0f);
		lavaTween.TweenInterval(0.5f);
		lavaTween.TweenCallback(Callable.From(() =>
		{
			_currentIndex = -1;
			ShowNextParagraph();
		}));
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("interact") || @event.IsActionPressed("jump"))
		{
			if (!_textComplete)
			{
				CreateTween().TweenProperty(_storyLabel, "visible_ratio", 1.0, 0.15f);
				_textComplete = true;
			}
			else
			{
				ShowNextParagraph();
			}
		}
	}

	private void ShowNextParagraph()
	{
		_currentIndex++;

		if (_currentIndex >= _paragraphs.Length)
		{
			var tween = CreateTween();
			tween.TweenProperty(_overlay, "color", new Color(0, 0, 0, 1), 1.0f);
			tween.TweenCallback(Callable.From(() =>
				GetTree().ChangeSceneToFile("res://Scenes/Level1.tscn")));
			return;
		}

		_storyLabel.Text = _paragraphs[_currentIndex];
		_storyLabel.VisibleRatio = 0;
		_textComplete = false;
		_hintLabel.Modulate = new Color(1, 1, 1, 0);

		var storyTween = CreateTween();
		storyTween.TweenProperty(_storyLabel, "visible_ratio", 1.0, _paragraphs[_currentIndex].Length * 0.03f);
		storyTween.SetEase(Tween.EaseType.InOut);
		storyTween.Finished += () =>
		{
			_textComplete = true;
			CreateTween().TweenProperty(_hintLabel, "modulate", new Color(1, 1, 1, 1), 0.5f);
		};
	}
}
