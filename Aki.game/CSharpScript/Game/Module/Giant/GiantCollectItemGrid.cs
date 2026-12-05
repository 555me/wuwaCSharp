using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.Giant;

public class GiantCollectItemGrid : LoopScrollMediumItemGrid<GiantCollectItemData>
{
	private int ItemId;

	private Action<int>? OnClickCallback;

	protected override void OnRefresh(GiantCollectItemData data, bool isSelected, int gridIndex)
	{
		ItemId = data.ItemId;
		OnClickCallback = data.OnClick;
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(ItemId);
		PropMediumItemGrid parameters = new PropMediumItemGrid
		{
			IsOmitBottomText = true,
			BottomText = $"{itemCountByConfigId}",
			ItemConfigId = ItemId,
			StarLevel = GiantConfig.GetItemQuality(ItemId),
			IsDisable = (data.IsLocked || data.IsDelivered == true),
			IsLockVisible = data.IsLocked,
			IsCheckTick = (data.IsDelivered == true)
		};
		Apply(parameters);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		OnClickCallback?.Invoke(ItemId);
	}
}
