using System;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class PowerRewardButtonItemData : IPowerRewardButtonItemData
{
	public int PowerNum { get; set; }

	public string RewardTextId { get; set; } = string.Empty;

	public string[]? RewardTextArgs { get; set; }

	public required Action RewardCallBack { get; set; }
}
