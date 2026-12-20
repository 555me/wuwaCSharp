using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsMapModeDisplayData
{
	public required EDartsMode Mode { get; init; }

	public required int LevelId { get; init; }

	public required List<DartsRewardItem> RewardPreview { get; init; }
}
