using System.Collections.Generic;

namespace CSharpScript.Game.Module.ItemReward;

public class DangoAbyssSuccessData : IDangoAbyssSuccessData
{
	public List<RewardItemData> RewardItemData { get; set; }

	public float Progress { get; set; }
}
