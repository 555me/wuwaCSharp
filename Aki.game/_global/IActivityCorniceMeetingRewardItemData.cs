using System;

public interface IActivityCorniceMeetingRewardItemData
{
	int RewardId { get; set; }

	Action OnClickFinishBtnCb { get; set; }
}
