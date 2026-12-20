using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

internal static class DartsRewardPreviewBuilder
{
	public static DartsValueResult<List<DartsRewardItem>> Build(int rewardId)
	{
		if (rewardId == 0)
		{
			return DartsResult.OkValue(new List<DartsRewardItem>());
		}
		Dictionary<int, int> dropPackagePreview = RewardConfig.Instance.GetDropPackagePreview(rewardId);
		if (dropPackagePreview == null)
		{
			return DartsResult.FailValue<List<DartsRewardItem>>(EDartsResultCode.InvalidConfig, $"DartLevel references missing reward {rewardId}");
		}
		List<DartsRewardItem> list = new List<DartsRewardItem>(dropPackagePreview.Count);
		foreach (var (itemId, count) in dropPackagePreview)
		{
			list.Add(new DartsRewardItem
			{
				ItemId = itemId,
				Count = count
			});
		}
		return DartsResult.OkValue(list);
	}
}
