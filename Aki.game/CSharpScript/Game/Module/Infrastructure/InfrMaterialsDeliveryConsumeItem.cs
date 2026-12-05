using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.Infrastructure;

public class InfrMaterialsDeliveryConsumeItem : LoopScrollMediumItemGrid<TItem>
{
	public Func<int, int> GetRolePositionFunc;

	public Func<int, bool> IsHighlightIndex;

	private int ItemId;

	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		ItemId = data.ItemData.ItemId;
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(ItemId);
		if (itemConfigData != null)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(ItemId);
			string text = "";
			text = ((itemCountByConfigId >= data.Count) ? $"<color=#ffd12f>{itemCountByConfigId}</color>/{data.Count}" : $"<color=#9d2437>{itemCountByConfigId}</color>/{data.Count}");
			PropMediumItemGrid parameters = new PropMediumItemGrid
			{
				Data = data,
				IsOmitBottomText = true,
				BottomText = text,
				ItemConfigId = ItemId,
				StarLevel = itemConfigData.QualityId
			};
			Apply(parameters);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		ItemController.Instance.OpenItemTipsByItemId(ItemId);
	}
}
