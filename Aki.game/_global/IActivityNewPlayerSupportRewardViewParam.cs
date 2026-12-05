using System.Collections.Generic;
using CSharpScript.Game.Module.ItemReward;

public interface IActivityNewPlayerSupportRewardViewParam
{
	RewardData<ICommonRewardInfo> RewardData { get; }

	List<int> TrialRoleList { get; }
}
