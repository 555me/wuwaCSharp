using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class BattlePassExtraRewardInfo : RewardInfo, IBattlePassExtraRewardInfo, IRewardInfo
{
	public List<RewardItemData> CommonItems { get; set; }

	public List<RewardItemData> ExtraItems { get; set; }

	public string? TipsTextId { get; set; }

	public Action LeftAction { get; set; }

	public Action RightAction { get; set; }

	public Action<bool>? FinishCallback { get; set; }
}
