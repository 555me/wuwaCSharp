using System;
using System.Collections.Generic;

public class MapAreaRewardParam : IMapAreaRewardParam
{
	public int InitValue { get; set; }

	public int MaxValue { get; set; }

	public List<DailyActivityDefine.IActivityGoalData> RewardDataList { get; set; }

	public Action GetRewardCallback { get; set; }
}
