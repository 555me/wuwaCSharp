using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using UnrealEngine;

public class SelectablePropMediumItemGrid : LoopScrollMediumItemGrid<SelectablePropData>
{
	public SelectablePropData? SelectablePropData;

	private Action<SelectablePropMediumItemGrid>? OnAfterApplyCallback;

	public override void OnSelected(bool fireEvent)
	{
		if (fireEvent)
		{
			SelectablePropData? selectablePropData = SelectablePropData;
			if (selectablePropData != null && selectablePropData.IsSelectFrameFollowClick)
			{
				SetSelected(bSelected: true, bForce: true);
				return;
			}
			LongPressButton reduceButton = new LongPressButton
			{
				IsVisible = true,
				LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
			};
			SetSelected(bSelected: true, bForce: true);
			SetReduceButton(reduceButton);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	public override void SetSelected(bool bSelected, bool bForce = false)
	{
		RefreshUi(SelectablePropData);
		base.SetSelected(bSelected, bForce);
	}

	protected override void OnStart()
	{
		((UUISelectableComponent)GetItemGridExtendToggle()).FocusListenerDelegate.Bind((Action)ShowItemTips);
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)((UUISelectableComponent)GetItemGridExtendToggle()).FocusListenerDelegate).Unbind();
		OnAfterApplyCallback = null;
	}

	private void ShowItemTips()
	{
		EventSystem.Instance.Emit(EEventName.OnSelectItemAdd, SelectablePropData.ItemId, SelectablePropData.IncId);
	}

	protected override void OnRefresh(SelectablePropData data, bool isSelected, int gridIndex)
	{
		SelectablePropData = data;
		SetSelected(data.IsSelectFrameFollowClick ? isSelected : (data.SelectedCount > 0), bForce: true);
		if (OnAfterApplyCallback != null)
		{
			OnAfterApplyCallback(this);
		}
	}

	public virtual void RefreshUi(SelectablePropData data)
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
			},
			IsLockVisible = itemDataBase.GetIsLock(),
			IsDeprecate = itemDataBase.GetIsDeprecated()
		};
		switch (itemDataType)
		{
		case InventoryDefine.EItemDataType.CommonItem:
			propMediumItemGrid.BuffIconType = (EMediumItemGridBuffType)itemConfigData.ItemBuffType;
			propMediumItemGrid.IsOmitBottomText = false;
			if (selectedCount > 0)
			{
				propMediumItemGrid.BottomTextId = "Text_ItemEnoughText_Text";
				propMediumItemGrid.BottomTextParameter = new object[2] { selectedCount, count };
			}
			else
			{
				propMediumItemGrid.BottomText = count.ToString();
			}
			break;
		case InventoryDefine.EItemDataType.WeaponItem:
		{
			WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(incId);
			if (weaponDataByIncId != null)
			{
				int resonanceLevel = weaponDataByIncId.GetResonanceLevel();
				propMediumItemGrid.Level = resonanceLevel;
				propMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
				propMediumItemGrid.BottomTextParameter = new object[1] { weaponDataByIncId.GetLevel() };
			}
			break;
		}
		case InventoryDefine.EItemDataType.PhantomItem:
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(incId);
			if (phantomBattleData != null)
			{
				propMediumItemGrid.ItemConfigId = phantomBattleData.GetConfigId(useSkin: true);
				propMediumItemGrid.QualityId = phantomBattleData.GetQuality();
				propMediumItemGrid.Level = phantomBattleData.GetCost();
				propMediumItemGrid.IsLevelTextUseChangeColor = true;
				propMediumItemGrid.BottomTextId = "VisionLevel";
				propMediumItemGrid.BottomTextParameter = new object[1] { phantomBattleData.GetPhantomLevel() };
				propMediumItemGrid.VisionFetterGroupId = phantomBattleData.GetFetterGroupId();
				propMediumItemGrid.IsOmitBottomText = true;
			}
			break;
		}
		default:
			if (selectedCount > 0)
			{
				propMediumItemGrid.BottomTextId = "Text_ItemEnoughText_Text";
				propMediumItemGrid.BottomTextParameter = new object[2] { selectedCount, count };
			}
			else
			{
				propMediumItemGrid.BottomText = count.ToString();
			}
			break;
		}
		Apply(propMediumItemGrid);
	}

	public virtual void RefreshCostCount()
	{
		if (SelectablePropData == null)
		{
			return;
		}
		InventoryDefine.EItemDataType itemDataType = SelectablePropData.ItemDataType;
		int selectedCount = SelectablePropData.SelectedCount;
		int count = SelectablePropData.Count;
		switch (itemDataType)
		{
		case InventoryDefine.EItemDataType.CommonItem:
			if (selectedCount > 0)
			{
				SetBottomTextId("Text_ItemEnoughText_Text", new object[2] { selectedCount, count });
			}
			else
			{
				SetBottomText(SelectablePropData.Count.ToString());
			}
			break;
		default:
			if (selectedCount > 0)
			{
				SetBottomTextId("Text_ItemEnoughText_Text", new object[2] { selectedCount, count });
			}
			else
			{
				SetBottomText(SelectablePropData.Count.ToString());
			}
			break;
		case InventoryDefine.EItemDataType.WeaponItem:
		case InventoryDefine.EItemDataType.PhantomItem:
			break;
		}
	}

	public void BindAfterApply(Action<SelectablePropMediumItemGrid> onAfterApplyCallback)
	{
		OnAfterApplyCallback = onAfterApplyCallback;
	}
}
