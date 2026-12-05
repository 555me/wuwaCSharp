namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public record RoundConfig
{
	public int Id { get; init; }

	public int LevelId { get; init; }

	public int Round { get; init; }

	public int ShapeId { get; init; }

	public int Color { get; init; }

	public int Gem { get; init; }

	public int GemFill { get; init; }
}
