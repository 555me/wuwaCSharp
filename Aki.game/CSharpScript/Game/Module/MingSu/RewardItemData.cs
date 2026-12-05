using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.MingSu;

public class RewardItemData : IRewardItemData
{
	public ItemConfig? ItemInfo { get; set; }

	public int Count { get; set; }
}
