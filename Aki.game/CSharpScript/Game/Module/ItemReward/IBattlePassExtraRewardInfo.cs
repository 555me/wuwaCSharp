using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public interface IBattlePassExtraRewardInfo : IRewardInfo
{
	List<RewardItemData> CommonItems { get; set; }

	List<RewardItemData> ExtraItems { get; set; }

	string? TipsTextId { get; set; }

	Action LeftAction { get; set; }

	Action RightAction { get; set; }

	Action<bool>? FinishCallback { get; set; }
}
