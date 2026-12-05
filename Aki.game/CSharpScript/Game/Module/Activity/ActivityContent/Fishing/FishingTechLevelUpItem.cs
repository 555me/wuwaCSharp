using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingTechLevelUpItem : LoopScrollMediumItemGrid<IFishingTechLevelUpItem>
{
	private int ItemId;

	protected override void OnRefresh(IFishingTechLevelUpItem data, bool isSelected, int gridIndex)
	{
		ItemId = data.ItemId;
		BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		int itemId = data.ItemId;
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData != null)
		{
			string text = "";
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemId);
			text = ((itemCountByConfigId >= data.ItemNeedNum) ? StringUtils.Format("<color=#ffffff>{0}</color>", new string[1] { itemCountByConfigId.ToString() }) : StringUtils.Format("<color=#c25757>{0}</color>", new string[1] { itemCountByConfigId.ToString() }));
			PropMediumItemGrid parameters = new PropMediumItemGrid
			{
				Data = data,
				ItemConfigId = itemId,
				StarLevel = itemConfigData.QualityId,
				BottomText = $"{text}/{data.ItemNeedNum}",
				IsOmitBottomText = false
			};
			Apply(parameters);
		}
	}

	protected override void OnExtendToggleClicked()
	{
		ItemController.Instance.OpenItemTipsByItemId(ItemId);
	}
}
