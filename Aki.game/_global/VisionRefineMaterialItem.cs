using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;

public class VisionRefineMaterialItem : LoopScrollMediumItemGrid<ISelectedData>
{
	protected override void OnRefresh(ISelectedData data, bool isSelected, int gridIndex)
	{
		int count = data.Count;
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(data.ItemId);
		string bottomText = "";
		if (count <= 0)
		{
			bottomText = itemCountByConfigId.ToString();
		}
		else if (itemCountByConfigId < count)
		{
			bottomText = StringUtils.Format("Text_ItemNotEnoughText_Text", new string[2]
			{
				itemCountByConfigId.ToString(),
				count.ToString()
			});
		}
		else if (itemCountByConfigId >= count)
		{
			bottomText = StringUtils.Format("Text_ItemEnoughText_Text", new string[2]
			{
				itemCountByConfigId.ToString(),
				count.ToString()
			});
		}
		PropMediumItemGrid parameters = new PropMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.ItemId,
			BottomText = bottomText
		};
		Apply(parameters);
	}

	protected override bool OnCanExecuteChange()
	{
		return false;
	}

	protected override void OnExtendToggleClicked()
	{
		ISelectedData selectedData = Data as ISelectedData;
		ItemController.Instance.OpenItemTipsByItemId(selectedData.ItemId);
	}
}
