using System.Collections.Generic;
using CSharpScript.Game.Module.ItemReward;

public class ActivityNewPlayerSupportRewardViewParam : IActivityNewPlayerSupportRewardViewParam
{
	public RewardData<ICommonRewardInfo> RewardData { get; set; }

	public List<int> TrialRoleList { get; set; }
}
