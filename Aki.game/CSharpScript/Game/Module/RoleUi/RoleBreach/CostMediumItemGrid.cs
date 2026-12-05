using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.RoleUi.RoleBreach;

public class CostMediumItemGrid : LoopScrollMediumItemGrid<ISelectedData>
{
	protected override void OnRefresh(ISelectedData data, bool isSelected, int gridIndex)
	{
		int itemId = data.ItemId;
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData == null)
		{
			return;
		}
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid();
		if (data.OnlyTextFlag == true)
		{
			propMediumItemGrid.Data = data;
			propMediumItemGrid.ItemConfigId = itemId;
			propMediumItemGrid.StarLevel = itemConfigData.QualityId;
			propMediumItemGrid.BottomText = data.Count.ToString();
			propMediumItemGrid.IsOmitBottomText = false;
		}
		else
		{
			int selectedCount = data.SelectedCount;
			int count = data.Count;
			string bottomTextId = "Text_ItemEnoughText_Text";
			if (selectedCount < count)
			{
				bottomTextId = "Text_ItemNotEnoughText_Text";
			}
			object[] bottomTextParameter = new object[2] { selectedCount, count };
			propMediumItemGrid.Data = data;
			propMediumItemGrid.ItemConfigId = itemId;
			propMediumItemGrid.StarLevel = itemConfigData.QualityId;
			propMediumItemGrid.BottomTextId = bottomTextId;
			propMediumItemGrid.BottomTextParameter = bottomTextParameter;
			propMediumItemGrid.IsOmitBottomText = false;
		}
		Apply(propMediumItemGrid);
	}
}
