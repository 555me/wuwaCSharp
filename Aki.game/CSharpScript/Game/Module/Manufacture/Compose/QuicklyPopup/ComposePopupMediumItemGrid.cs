using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi.RoleBreach;

namespace CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;

public class ComposePopupMediumItemGrid : CostMediumItemGrid
{
	public bool UseSelectedCoin = true;

	protected override void OnRefresh(ISelectedData data, bool isSelected, int gridIndex)
	{
		if (data.ItemId == 2)
		{
			RefreshCoinItem(data);
		}
		else
		{
			base.OnRefresh(data, isSelected, gridIndex);
		}
	}

	private void RefreshCoinItem(ISelectedData data)
	{
		int itemId = data.ItemId;
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData != null)
		{
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				Data = data,
				ItemConfigId = itemId,
				StarLevel = itemConfigData.QualityId,
				IsOmitBottomText = false
			};
			bool flag = data.SelectedCount >= data.Count;
			if (UseSelectedCoin)
			{
				propMediumItemGrid.BottomTextId = (flag ? "AutoSynthesis_CellCreditEnough_Num" : "AutoSynthesis_CellCreditLack_Num");
				object[] bottomTextParameter = new string[1] { data.SelectedCount.ToString() };
				propMediumItemGrid.BottomTextParameter = bottomTextParameter;
			}
			else if (flag)
			{
				propMediumItemGrid.BottomTextId = "AutoSynthesis_CellCreditEnough_Num";
				object[] bottomTextParameter = new string[1] { data.Count.ToString() };
				propMediumItemGrid.BottomTextParameter = bottomTextParameter;
			}
			else
			{
				propMediumItemGrid.BottomText = data.Count.ToString();
			}
			Apply(propMediumItemGrid);
		}
	}
}
