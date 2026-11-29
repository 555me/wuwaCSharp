using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.MingSu;

public interface IRewardItemData
{
	ItemConfig? ItemInfo { get; }

	int Count { get; }
}
