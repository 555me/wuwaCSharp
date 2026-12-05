using System.Collections.Generic;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public record TetrisGemSnapshot
{
	public required Dictionary<EGemType, int> CollectedGems { get; init; }

	public required List<EGemType> CurrentGemBag { get; init; }

	public required Dictionary<EGemType, int> SpawnCounts { get; init; }
}
