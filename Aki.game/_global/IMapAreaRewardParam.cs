using System;
using System.Collections.Generic;

public interface IMapAreaRewardParam
{
	int InitValue { get; }

	int MaxValue { get; }

	List<DailyActivityDefine.IActivityGoalData> RewardDataList { get; }

	Action GetRewardCallback { get; }
}
