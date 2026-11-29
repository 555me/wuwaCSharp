using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsLevelGroupCompletion
{
	public required int LevelGroupId { get; init; }

	public required HashSet<int> CompletedLevelIds { get; init; }
}
