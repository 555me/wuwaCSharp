using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class EncircleRewardInfo : RewardInfo, IEncircleRewardInfo, IRewardInfo
{
	public bool IsSuccess { get; set; }

	public int? Score { get; set; }

	public int? RecordScore { get; set; }

	public List<RewardItemData>? CommonItems { get; set; }
}
