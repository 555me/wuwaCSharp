using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsMapMarkDisplayData
{
	public required int MapMarkId { get; init; }

	public required int LevelGroupId { get; init; }

	public required List<DartsMapModeDisplayData> Modes { get; init; }
}
