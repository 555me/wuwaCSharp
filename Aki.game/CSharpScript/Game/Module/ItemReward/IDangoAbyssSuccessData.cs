using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public interface IDangoAbyssSuccessData
{
	List<RewardItemData> RewardItemData { get; set; }

	float Progress { get; set; }
}
