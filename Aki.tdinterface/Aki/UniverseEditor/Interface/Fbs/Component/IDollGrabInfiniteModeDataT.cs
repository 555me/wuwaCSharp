using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDollGrabInfiniteModeDataT
{
	public List<IDollGrabStandbyPoolItemT> StandbyItemPool { get; set; }

	public string RefreshIntervalCurve { get; set; }

	public List<IDollGrabInfiniteStageConfigT> StageConfigs { get; set; }

	public List<IDollGrabInfiniteScoreRewardT> ScoreRewards { get; set; }

	public IDollGrabInfiniteScoreRewardT ScoreReward { get; set; }

	public int UnlockConditionGroupId { get; set; }

	public byte NullMask { get; set; }

	public IDollGrabInfiniteModeDataT()
	{
		StandbyItemPool = null;
		RefreshIntervalCurve = null;
		StageConfigs = null;
		ScoreRewards = null;
		ScoreReward = null;
		UnlockConditionGroupId = 0;
		NullMask = 0;
	}
}
