using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;

public class SelectablePropVisionRecoveryItemGrid : SelectablePropMediumItemGrid
{
	public override void RefreshCostCount()
	{
		if (SelectablePropData != null)
		{
			RefreshUi(SelectablePropData);
		}
	}

	public override void RefreshUi(SelectablePropData data)
	{
		SelectablePropData = data;
		InventoryModel instance = InventoryModel.Instance;
		int incId = data.IncId;
		int itemId = data.ItemId;
		InventoryDefine.EItemDataType itemDataType = data.ItemDataType;
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData == null)
		{
			return;
		}
		ItemDataBase itemDataBase = null;
		itemDataBase = ((incId <= 0) ? ((ItemDataBase)instance.GetCommonItemData(itemId)) : ((ItemDataBase)instance.GetAttributeItemData(incId)));
		if (itemDataBase == null)
		{
			return;
		}
		int selectedCount = SelectablePropData.SelectedCount;
		int count = SelectablePropData.Count;
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			ItemConfigId = itemId,
			StarLevel = itemConfigData.QualityId,
			ReduceButtonInfo = new LongPressButton
			{
				IsVisible = (selectedCount > 0),
				LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
			}
		};
		if (itemDataType == InventoryDefine.EItemDataType.PhantomItem)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(incId);
			if (phantomBattleData != null)
			{
				int phantomLevel = phantomBattleData.GetPhantomLevel();
				int exp = phantomBattleData.GetExp();
				propMediumItemGrid.ItemConfigId = phantomBattleData.GetConfigId(useSkin: true);
				propMediumItemGrid.QualityId = phantomBattleData.GetQuality();
				propMediumItemGrid.Level = phantomBattleData.GetCost();
				propMediumItemGrid.IsLevelTextUseChangeColor = true;
				propMediumItemGrid.BottomTextId = "VisionLevel";
				propMediumItemGrid.IsDisable = phantomLevel > 1 || exp > 0 || (SelectablePropData.OnlyGold && phantomBattleData.GetQuality() < 5);
				propMediumItemGrid.BottomTextParameter = new object[1] { phantomBattleData.GetPhantomLevel() };
				propMediumItemGrid.VisionFetterGroupId = phantomBattleData.GetFetterGroupId();
				propMediumItemGrid.IsOmitBottomText = true;
				propMediumItemGrid.IsLockVisible = phantomBattleData.GetIsLock();
				propMediumItemGrid.IsDeprecate = phantomBattleData.GetIsDeprecated();
				if (itemDataBase is PhantomItemData phantomItemData)
				{
					propMediumItemGrid.StackDisplayInfo = new PhantomStackDisplay
					{
						StackCount = phantomItemData.GetStackCount(),
						SelectedCount = selectedCount,
						CanStack = PhantomStackUtil.CanStackWithSameSpec(phantomBattleData)
					};
				}
			}
		}
		else if (selectedCount > 0)
		{
			propMediumItemGrid.BottomTextId = "Text_ItemEnoughText_Text";
			propMediumItemGrid.BottomTextParameter = new object[2] { selectedCount, count };
		}
		else
		{
			propMediumItemGrid.BottomText = count.ToString();
		}
		Apply(propMediumItemGrid);
	}
}
