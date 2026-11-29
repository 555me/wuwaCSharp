using CSharpScript.Game.Module.Common.MediumItemGrid;

public class ItemInteractionMediumItemGrid : LoopScrollMediumItemGrid<ItemInteractionPanelItemData>
{
	private int ItemCount;

	private ItemInteractionPanelItemData? ItemInteractionPanelItemData;

	protected override void OnRefresh(ItemInteractionPanelItemData data, bool isSelected, int gridIndex)
	{
		ItemInteractionPanelItemData = data;
		int itemConfigId = data.ItemConfigId;
		ItemCount = InventoryModel.Instance.GetItemCountByConfigId(itemConfigId);
		int currentCount = data.GetCurrentCount();
		int needCount = data.NeedCount;
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			ItemConfigId = itemConfigId,
			IsDisable = !data.IsEnable()
		};
		if (currentCount > 0)
		{
			propMediumItemGrid.BottomTextId = "ItemCountSelected";
			propMediumItemGrid.BottomTextParameter = new object[2] { currentCount, ItemCount };
			propMediumItemGrid.ReduceButtonInfo = new LongPressButton
			{
				IsVisible = true,
				LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
			};
		}
		else if (ItemCount < needCount)
		{
			propMediumItemGrid.BottomTextId = "ItemCountNotEnough";
			propMediumItemGrid.BottomTextParameter = new object[1] { ItemCount };
		}
		else
		{
			propMediumItemGrid.BottomText = ItemCount.ToString();
		}
		Apply(propMediumItemGrid);
		SetSelected(data.IsSelected, bForce: true);
	}

	public override void OnSelected(bool fireEvent)
	{
		if (ItemInteractionPanelItemData != null)
		{
			ItemInteractionPanelItemData.IsSelected = true;
		}
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		if (ItemInteractionPanelItemData != null)
		{
			ItemInteractionPanelItemData.IsSelected = false;
		}
		SetSelected(bSelected: false);
	}
}
