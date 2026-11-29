using System;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.WorldMap.SubViews;

public class MapSubViewRewardItem : LoopScrollSmallItemGrid<TItem>
{
	public Func<int, int>? GetRolePositionFunc;

	public Func<int, bool>? IsHighlightIndex;

	private int ItemId;

	protected override void OnRefresh(TItem data, bool isSelected, int gridIndex)
	{
		ItemId = data.ItemData.ItemId;
		if (InventoryConfig.Instance.GetItemConfigData(ItemId) != null)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(ItemId);
			string text = "";
			text = ((itemCountByConfigId >= data.Count) ? $"<color=#ffd12f>{itemCountByConfigId}</color>/{data.Count}" : $"<color=#9d2437>{itemCountByConfigId}</color>/{data.Count}");
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = data,
				BottomText = text,
				ItemConfigId = ItemId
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
