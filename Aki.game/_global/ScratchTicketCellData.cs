using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

public class ScratchTicketCellData
{
	public readonly int Index;

	private TItem? ItemBase;

	public ScratchTicketCellData(int index)
	{
		Index = index;
	}

	public void SetRewardItem(ScratchCardRewardData reward)
	{
		ItemBase = new TItem(new InventoryDefine.GetItemData(reward.ItemId, 0), reward.Num);
	}

	public bool IsLock()
	{
		return !ItemBase.HasValue;
	}

	public TItem? GetItemData()
	{
		return ItemBase;
	}
}
