using CSharpScript.Game.Module.Inventory;

public class BattlePassRewardItem
{
	public TItem? Item;

	public EBattlePassItemType? ItemType;

	public BattlePassRewardItem(int itemId, int itemCount, EBattlePassItemType itemType = EBattlePassItemType.Locked)
	{
		Item = new TItem(new InventoryDefine.GetItemData(itemId, 0), itemCount);
		ItemType = itemType;
	}
}
