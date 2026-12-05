using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class DynamicEntityRewardComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public IDynamicTrafficReward RewardType;

	public List<EClaimDynamicEntityRewardType>? ClaimTypes;

	public List<ActionInfo>? RewardActions;
}
