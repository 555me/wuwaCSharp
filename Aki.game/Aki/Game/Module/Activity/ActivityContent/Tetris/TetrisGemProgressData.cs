namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public record TetrisGemProgressData
{
	public int GemId { get; init; }

	public int CurrentGemCount { get; init; }

	public int TargetGemCount { get; init; }
}
