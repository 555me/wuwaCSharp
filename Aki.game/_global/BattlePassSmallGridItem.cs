using CSharpScript.Game.Module.Inventory;

public class BattlePassSmallGridItem : CommonItemSmallItemGrid
{
	public void RefreshItem(TItem data, EBattlePassItemType type)
	{
		InventoryDefine.IGetItemData itemData = data.ItemData;
		int count = data.Count;
		ConfigId = itemData.ItemId;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = ConfigId,
			BottomText = ((count > 0) ? $"{count}" : ""),
			IsReceivedVisible = (type == EBattlePassItemType.HasGet),
			IsLockVisible = (type == EBattlePassItemType.Locked),
			IsReceivableVisible = (type == EBattlePassItemType.CanGet)
		};
		Apply(parameters);
	}

	protected override void OnExtendToggleClicked()
	{
	}
}
