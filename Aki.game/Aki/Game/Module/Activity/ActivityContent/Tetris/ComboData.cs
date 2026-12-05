namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public record ComboData
{
	public TetrisClearInfo ClearInfo { get; init; }

	public int ComboCount { get; init; }

	public int Score { get; init; }

	public EGameMode GameMode { get; init; }
}
