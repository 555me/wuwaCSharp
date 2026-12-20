using System;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

public class SkinRewardItemGrid : LoopScrollSmallItemGrid<SkinRewardData>
{
	private int ConfigId;

	public Action<int>? OnClickRecommendSkinButtonCallback;

	protected override void OnRefresh(SkinRewardData data, bool isSelected, int gridIndex)
	{
		Refresh(data, isSelected, gridIndex);
	}

	public override void Refresh(SkinRewardData data, bool isSelected, int gridIndex)
	{
		TItem value = data.ItemData.Value;
		InventoryDefine.IGetItemData itemData = value.ItemData;
		int num = 0;
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(itemData.ItemId);
		if (itemDataTypeByConfigId == InventoryDefine.EItemDataType.VirtualItem || itemDataTypeByConfigId == InventoryDefine.EItemDataType.CommonItem)
		{
			num = value.Count;
		}
		ConfigId = itemData.ItemId;
		PropSmallItemGrid parameters = new PropSmallItemGrid
		{
			Data = data,
			ItemConfigId = ConfigId,
			IsReceivedVisible = data.FinishState,
			BottomText = ((num > 0) ? $"{num}" : "")
		};
		Apply(parameters);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		bool canSkip = InventoryConfig.Instance.GetItemConfigData(ConfigId).PreviewType == ESkipName.SkipToMechaDiyPreview;
		ItemController.Instance.OpenItemTipsByItemId(ConfigId, canSkip);
		OnClickRecommendSkinButtonCallback?.Invoke(ConfigId);
	}
}
