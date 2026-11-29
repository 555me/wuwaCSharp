namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public record TetrisScoreSnapshot
{
	public int CurrentScore { get; init; }

	public int LastClearTurn { get; init; }

	public int ComboCount { get; init; }

	public int MaxComboCount { get; init; }
}
