using Godot;

public partial class DeathZone : Area2D
{
	public override void _Ready()
	{
		var tileMap = GetNodeOrNull<TileMapLayer>("../TileMapLayer");
		if (tileMap == null)
			return;

		var usedRect = tileMap.GetUsedRect();
		var tileSize = tileMap.TileSet.TileSize;

		float mapLeft = usedRect.Position.X * tileSize.X;
		float mapRight = (usedRect.Position.X + usedRect.Size.X) * tileSize.X;
		float mapBottom = (usedRect.Position.Y + usedRect.Size.Y) * tileSize.Y;
		float mapWidth = mapRight - mapLeft;

		Position = new Vector2(mapLeft + mapWidth / 2, mapBottom + 16);

		var shape = new RectangleShape2D();
		shape.Size = new Vector2(mapWidth + 32, 32);
		GetNode<CollisionShape2D>("CollisionShape2D").Shape = shape;

		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (body is Player)
			GetTree().ChangeSceneToFile("res://Scenes/GameOver.tscn");
	}
}
