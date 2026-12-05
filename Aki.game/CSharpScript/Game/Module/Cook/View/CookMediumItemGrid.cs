using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.Cook.View;

public class CookMediumItemGrid : LoopScrollMediumItemGrid<ICookItemData>
{
	private LevelSequencePlayer? SequencePlayer;

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer.Clear();
		SequencePlayer = null;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	protected override void OnRefresh(ICookItemData data, bool isSelected, int gridIndex)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		if (data is ICookingData cookingData)
		{
			SetSelected(isSelected);
			int itemId = data.ItemId;
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				Data = data,
				IsNewVisible = data.IsNew,
				IsProhibit = !data.IsUnLock,
				IsOmitBottomText = true
			};
			ECookListType mainType = data.MainType;
			if (mainType == ECookListType.Machining)
			{
				CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(itemId);
				int finalItemId = cookProcessedById.FinalItemId;
				CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(finalItemId);
				if (itemConfigData == null)
				{
					return;
				}
				bool flag = CookController.Instance.CheckCanProcessed(itemId) && data.IsUnLock;
				propMediumItemGrid.IsDisable = data.IsUnLock && !flag;
				propMediumItemGrid.BottomTextId = itemConfigData.Name;
				propMediumItemGrid.ItemConfigId = finalItemId;
				propMediumItemGrid.StarLevel = itemConfigData.QualityId;
			}
			if (mainType == ECookListType.Cooking)
			{
				CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(itemId);
				int foodItemId = cookFormulaById.FoodItemId;
				CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(foodItemId);
				if (itemConfigData2 == null)
				{
					return;
				}
				bool flag2 = CookController.Instance.CheckCanCook(itemId) && data.IsUnLock;
				propMediumItemGrid.IsDisable = data.IsUnLock && !flag2;
				propMediumItemGrid.BottomTextId = itemConfigData2.Name;
				propMediumItemGrid.ItemConfigId = cookFormulaById.FoodItemId;
				propMediumItemGrid.StarLevel = itemConfigData2.QualityId;
				propMediumItemGrid.IsTimeFlagVisible = cookingData.ExistEndTime > 0.0;
			}
			Apply(propMediumItemGrid);
		}
		else
		{
			if (!(data is IMachiningData))
			{
				return;
			}
			SetSelected(isSelected);
			int itemId2 = data.ItemId;
			PropMediumItemGrid propMediumItemGrid2 = new PropMediumItemGrid
			{
				Data = data,
				IsNewVisible = data.IsNew,
				IsProhibit = !data.IsUnLock,
				IsOmitBottomText = true
			};
			if (data.MainType == ECookListType.Machining)
			{
				CookProcessed cookProcessedById2 = CookConfig.Instance.GetCookProcessedById(itemId2);
				int finalItemId2 = cookProcessedById2.FinalItemId;
				Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(finalItemId2);
				if (!config.HasValue)
				{
					return;
				}
				bool flag3 = CookController.Instance.CheckCanProcessed(itemId2) && data.IsUnLock;
				propMediumItemGrid2.IsDisable = data.IsUnLock && !flag3;
				ItemInfo value = config.Value;
				propMediumItemGrid2.BottomTextId = value.Name;
				propMediumItemGrid2.ItemConfigId = finalItemId2;
				value = config.Value;
				propMediumItemGrid2.StarLevel = value.QualityId;
			}
			Apply(propMediumItemGrid2);
		}
	}
}
