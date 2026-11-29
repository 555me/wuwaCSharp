using System;

public class ActivityCorniceMeetingRewardItemData : IActivityCorniceMeetingRewardItemData
{
	public int RewardId { get; set; }

	public Action OnClickFinishBtnCb { get; set; }
}
