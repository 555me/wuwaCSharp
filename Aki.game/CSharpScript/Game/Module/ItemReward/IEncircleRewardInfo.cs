using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public interface IEncircleRewardInfo : IRewardInfo
{
	bool IsSuccess { get; set; }

	int? Score { get; set; }

	int? RecordScore { get; set; }

	List<RewardItemData>? CommonItems { get; set; }
}
