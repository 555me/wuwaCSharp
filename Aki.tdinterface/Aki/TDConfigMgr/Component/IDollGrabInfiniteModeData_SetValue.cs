using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IDollGrabInfiniteModeData_SetValue
{
	public List<IDollGrabStandbyPoolItem> StandbyItemPool;

	public string RefreshIntervalCurve;

	public List<IDollGrabInfiniteStageConfig>? StageConfigs;

	public List<IDollGrabInfiniteScoreReward>? ScoreRewards;

	public IDollGrabInfiniteScoreReward? ScoreReward;

	public int? UnlockConditionGroupId;
}
