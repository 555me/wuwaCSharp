using System;
using System.Collections.Generic;

public interface IWeeklyRogueRewardPopViewData
{
	int SinglePowerCost { get; set; }

	Action<int, int> RewardCallBack { get; set; }

	Action? CloseCallBack { get; set; }

	List<int> AvailableSilentArea { get; set; }

	int FreeCount { get; set; }

	int FreeMax { get; set; }
}
