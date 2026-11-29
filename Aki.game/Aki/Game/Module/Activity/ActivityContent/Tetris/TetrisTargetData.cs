namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public record TetrisTargetData
{
	public required string Icon { get; init; }

	public int Num { get; init; }

	public required string Tip { get; init; }
}
