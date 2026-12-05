using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class RoguelikeBossChallengeData : IRoguelikeBossChallengeData
{
	public bool IsNewRecord { get; set; }

	public int PassTime { get; set; }

	public int InstId { get; set; }

	public int BossTotalCount { get; set; }

	public IReadOnlyList<int> FinishedBossIdList { get; set; }

	public int? CurrentBossId { get; set; }
}
