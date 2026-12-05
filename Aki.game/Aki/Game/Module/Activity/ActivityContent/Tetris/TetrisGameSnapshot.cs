using System.Collections.Generic;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public record TetrisGameSnapshot
{
	public required TetrisCellData[,] BoardCells { get; init; }

	public required List<BlockInstance?> HandShapes { get; init; }

	public TetrisScoreSnapshot ScoreSnapshot { get; init; }

	public TetrisGemSnapshot GemSnapshot { get; init; }

	public int CurrentRoundIndex { get; init; }

	public int CurrentStageIndex { get; init; }

	public int PlaceCount { get; init; }
}
