using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using UnrealEngine;

public class VisionRefineMediumItemGrid : LoopScrollMediumItemGrid<PhantomItemData>
{
	public Func<PhantomItemData?, bool>? CheckSelectByView;

	public Func<PhantomItemData?, bool>? CheckFocusByView;

	public Func<PhantomItemData?, bool>? CheckWarningByView;

	public Func<PhantomItemData?, int>? GetSelectedCountByView;

	public Func<EVisionRefineRefineType>? GetRefineType;

	private PhantomItemData? ItemData => Data as PhantomItemData;

	protected override void OnStart()
	{
		base.OnStart();
		((UUISelectableComponent)GetItemGridExtendToggle()).FocusListenerDelegate.Bind((Action)ShowItemTips);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		((FScriptDelegate)((UUISelectableComponent)GetItemGridExtendToggle()).FocusListenerDelegate).Unbind();
	}

	protected override void OnRefresh(PhantomItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshPrivate(data);
	}

	private void RefreshPrivate(PhantomItemData data)
	{
		int uniqueId = data.GetUniqueId();
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(uniqueId);
		if (phantomBattleData == null)
		{
			return;
		}
		InventoryDefine.EItemDataType itemDataType = data.GetItemDataType();
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.GetConfigId(),
			IsLockVisible = data.GetIsLock(),
			IsDeprecate = data.GetIsDeprecated(),
			StarLevel = data.GetQuality()
		};
		if (itemDataType == InventoryDefine.EItemDataType.PhantomItem)
		{
			PropMediumItemGrid propMediumItemGrid2 = propMediumItemGrid;
			EVisionRefineRefineType eVisionRefineRefineType = GetRefineType?.Invoke() ?? EVisionRefineRefineType.Main;
			propMediumItemGrid2.ItemConfigId = phantomBattleData.GetConfigId(useSkin: true);
			propMediumItemGrid2.QualityId = phantomBattleData.GetQuality();
			propMediumItemGrid2.Level = phantomBattleData.GetCost();
			propMediumItemGrid2.IsLevelTextUseChangeColor = true;
			propMediumItemGrid2.BottomTextId = "VisionLevel";
			propMediumItemGrid2.BottomTextParameter = new object[1] { phantomBattleData.GetPhantomLevel() };
			propMediumItemGrid2.VisionFetterGroupId = phantomBattleData.GetFetterGroupId();
			propMediumItemGrid2.IsOmitBottomText = true;
			propMediumItemGrid2.IsDisable = !phantomBattleData.GetVisionIfCanRefine(eVisionRefineRefineType);
			bool flag = false;
			if (CheckSelectByView != null)
			{
				flag = CheckSelectByView(data);
			}
			if (eVisionRefineRefineType != EVisionRefineRefineType.Main && !flag && PhantomBattleController.Instance.CheckIsEquip(uniqueId))
			{
				int uniqueId2 = phantomBattleData.GetUniqueId();
				int? equipRole = PhantomBattleController.Instance.GetEquipRole(uniqueId2);
				bool value = PhantomBattleModel.Instance.CheckPhantomIsMain(uniqueId2);
				propMediumItemGrid2.VisionRoleHeadInfo = new VisionRoleHeadInfo
				{
					RoleConfigId = equipRole,
					VisionUniqueId = uniqueId2
				};
				propMediumItemGrid2.IsMainVisionVisible = value;
			}
			SetSelected(CheckFocusByView?.Invoke(data) ?? flag, bForce: true);
			bool value2 = flag && phantomBattleData.GetVisionIfCanRefine(eVisionRefineRefineType);
			switch (eVisionRefineRefineType)
			{
			case EVisionRefineRefineType.Main:
			{
				propMediumItemGrid2.ReduceButtonInfo = new LongPressButton
				{
					IsVisible = value2
				};
				bool value3 = false;
				if (CheckWarningByView != null)
				{
					value3 = CheckWarningByView(ItemData);
				}
				propMediumItemGrid2.IsWarning = value3;
				propMediumItemGrid2.IsGreenSelected = false;
				break;
			}
			case EVisionRefineRefineType.Sub:
				propMediumItemGrid2.ReduceButtonInfo = new LongPressButton
				{
					IsVisible = false
				};
				propMediumItemGrid2.IsWarning = false;
				propMediumItemGrid2.IsGreenSelected = value2;
				break;
			}
			int selectedCount = GetSelectedCountByView?.Invoke(data) ?? 0;
			propMediumItemGrid2.StackDisplayInfo = new PhantomStackDisplay
			{
				StackCount = data.GetStackCount(),
				SelectedCount = selectedCount,
				CanStack = PhantomStackUtil.CanStackWithSameSpec(phantomBattleData)
			};
		}
		else
		{
			propMediumItemGrid.BottomText = data.GetCount().ToString();
		}
		Apply(propMediumItemGrid);
	}

	public void RefreshByView(PhantomItemData data)
	{
		RefreshPrivate(data);
	}

	private void ShowItemTips()
	{
		PhantomItemData itemData = ItemData;
		if (itemData != null)
		{
			EventSystem.Instance.Emit(EEventName.OnSelectItemAdd, itemData.GetConfigId(), itemData.GetUniqueId());
		}
	}
}
