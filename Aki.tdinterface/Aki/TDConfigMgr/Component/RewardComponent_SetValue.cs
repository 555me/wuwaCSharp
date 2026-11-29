using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class RewardComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public int RewardId;

	public ERewardType RewardType;

	public EDropEvent? DropOnEvent;

	public IRewardRefreshConfig? RefreshConfig;

	public List<int>? RewardIdList;
}
