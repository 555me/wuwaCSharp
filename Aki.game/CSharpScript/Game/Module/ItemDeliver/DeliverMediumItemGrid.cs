using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.ItemDeliver;

public class DeliverMediumItemGrid : LoopScrollMediumItemGrid<DeliverSlotData>
{
	protected override void OnRefresh(DeliverSlotData data, bool isSelected, int gridIndex)
	{
		if (data.HasItem())
		{
			int needCount = data.GetNeedCount();
			int currentCount = data.GetCurrentCount();
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				Data = data,
				ItemConfigId = data.GetCurrentItemConfigId()
			};
			if (data.GetItemRangeList().Count > 1)
			{
				propMediumItemGrid.ReduceButtonInfo = new LongPressButton
				{
					IsVisible = (currentCount > 0),
					LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
				};
			}
			if (currentCount < needCount)
			{
				propMediumItemGrid.BottomTextId = "DeliverSlotCountNotEnough";
				propMediumItemGrid.BottomTextParameter = new object[2] { currentCount, needCount };
			}
			else
			{
				propMediumItemGrid.BottomText = $"{currentCount}/{needCount}";
			}
			Apply(propMediumItemGrid);
		}
		else
		{
			EmptyItemGrid parameters = new EmptyItemGrid
			{
				Data = data,
				BottomText = $"{data.GetCurrentCount()}/{data.GetNeedCount()}"
			};
			Apply(parameters);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		DeliverSlotData deliverSlotData = Data as DeliverSlotData;
		if (deliverSlotData.HasItem())
		{
			ItemController.Instance.OpenItemTipsByItemId(deliverSlotData.GetCurrentItemConfigId());
		}
	}
}
