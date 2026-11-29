using System;

namespace CSharpScript.Game.Module.InstanceDungeon;

public interface IPowerRewardButtonItemData
{
	int PowerNum { get; set; }

	string RewardTextId { get; set; }

	string[]? RewardTextArgs { get; set; }

	Action RewardCallBack { get; set; }
}
