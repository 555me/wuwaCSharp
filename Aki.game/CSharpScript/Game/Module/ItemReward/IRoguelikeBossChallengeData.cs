using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public interface IRoguelikeBossChallengeData
{
	bool IsNewRecord { get; set; }

	int PassTime { get; set; }

	int InstId { get; set; }

	int BossTotalCount { get; set; }

	IReadOnlyList<int> FinishedBossIdList { get; set; }

	int? CurrentBossId { get; set; }
}
