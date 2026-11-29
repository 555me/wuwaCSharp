using System;
using System.Collections.Generic;

public class WeeklyRogueRewardPopViewData : IWeeklyRogueRewardPopViewData
{
	public int SinglePowerCost { get; set; }

	public Action<int, int> RewardCallBack { get; set; }

	public Action? CloseCallBack { get; set; }

	public List<int> AvailableSilentArea { get; set; }

	public int FreeCount { get; set; }

	public int FreeMax { get; set; }
}
