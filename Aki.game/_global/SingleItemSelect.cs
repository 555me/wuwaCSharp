using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SingleItemSelect
{
	private ISelectedData? CurrentSelectItem;

	private MediumItemGrid? ItemGridVariantSelect;

	private Func<List<ItemDataBase>>? GetItemList;

	private Action<ISelectedData>? OnItemSelectChange;

	private readonly CommonItemSelectViewOpenViewData<ItemDataBase> ViewOpenData = new CommonItemSelectViewOpenViewData<ItemDataBase>();

	private readonly SelectableComponentData ViewSelectData = new SelectableComponentData();

	private ESingleItemSelectViewType OpenViewType;

	private int UseWayId;

	private bool InitSortToggleState;

	public void Init(UUIItem uiItem, ESingleItemSelectViewType openViewType = ESingleItemSelectViewType.Right)
	{
		ItemGridVariantSelect = new MediumItemGrid();
		ItemGridVariantSelect.Initialize(((UActorComponent)uiItem).GetOwner());
		EmptyItemGrid parameters = new EmptyItemGrid();
		ItemGridVariantSelect.Apply(parameters);
		OpenViewType = openViewType;
		ItemGridVariantSelect.BindEmptySlotButtonCallback((MediumItemGridButtonCallback _) =>
		{
			OpenItemSelectView();
		});
		ItemGridVariantSelect.BindReduceButtonCallback((MediumItemGridButtonCallback _) =>
		{
			OpenItemSelectView();
		});
		ItemGridVariantSelect.BindOnExtendToggleRelease((MediumItemGridExtendCallback _) =>
		{
			OpenItemSelectView();
		});
		ItemGridVariantSelect.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
		ItemGridVariantSelect.SetReduceButton(null);
		ViewSelectData.IsSingleSelected = true;
		ViewSelectData.OnChangeSelectedFunction = OnChangeSameMonsterSelectedFunction;
		ViewSelectData.CheckIfCanAddFunction = CheckIfCanAdd;
		ViewOpenData.SelectableComponentData = ViewSelectData;
	}

	public void OpenItemSelectView()
	{
		List<ISelectedData> list = new List<ISelectedData>();
		if (CurrentSelectItem != null)
		{
			list.Add(CurrentSelectItem);
		}
		ViewOpenData.ItemDataBaseList = GetItemList();
		ViewOpenData.SelectedDataList = list;
		ViewOpenData.UseWayId = (EFilterSortGroupId)UseWayId;
		ViewOpenData.InitSortToggleState = InitSortToggleState;
		if (OpenViewType == ESingleItemSelectViewType.Right)
		{
			UiManager.Instance.OpenView(EUiViewName.CommonItemSelectViewRight, ViewOpenData);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.CommonItemSelectViewLeft, ViewOpenData);
		}
	}

	public void SetUseWayId(int useWayId)
	{
		UseWayId = useWayId;
	}

	public void SetInitSortToggleState(bool bSelect)
	{
		InitSortToggleState = bSelect;
	}

	private void OnChangeSameMonsterSelectedFunction(List<ISelectedData> currentSelectedData, SelectableExpData expData)
	{
		if (currentSelectedData != null && currentSelectedData.Count > 0)
		{
			CurrentSelectItem = currentSelectedData[0];
		}
		else
		{
			CurrentSelectItem = null;
		}
		RefreshCurrentSelectItemGrid();
	}

	private bool CheckIfCanAdd(List<ISelectedData> currentSelectedData, int uniqueId, int itemId, int count)
	{
		if (CurrentSelectItem != null && uniqueId == CurrentSelectItem.IncId && itemId == CurrentSelectItem.ItemId && count > 0)
		{
			return false;
		}
		return true;
	}

	private void RefreshCurrentSelectItemGrid()
	{
		if (CurrentSelectItem == null)
		{
			ItemGridVariantSelect.SetSelected(bSelected: false);
			EmptyItemGrid parameters = new EmptyItemGrid();
			ItemGridVariantSelect.Apply(parameters);
		}
		else
		{
			int incId = CurrentSelectItem.IncId;
			int itemId = CurrentSelectItem.ItemId;
			InventoryModel instance = InventoryModel.Instance;
			ItemDataBase itemDataBase = instance.GetAttributeItemData(incId);
			if (itemDataBase == null)
			{
				itemDataBase = instance.GetCommonItemData(itemId);
			}
			PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
			{
				ItemConfigId = itemId,
				StarLevel = itemDataBase.GetQuality()
			};
			if (itemDataBase is AttributeItemData)
			{
				propMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
				if (itemDataBase is PhantomItemData)
				{
					ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
					PhantomBattleModel instance2 = PhantomBattleModel.Instance;
					PhantomBattleData phantomBattleData = instance2.GetPhantomBattleData(incId);
					int phantomLevel = instance2.GetPhantomBattleData(incId).GetPhantomLevel();
					propMediumItemGrid.BottomTextParameter = new object[1] { phantomLevel };
					propMediumItemGrid.BottomTextId = itemConfigData.Name;
					propMediumItemGrid.StarLevel = itemConfigData.QualityId;
					propMediumItemGrid.Level = phantomBattleData.GetCost();
					propMediumItemGrid.IsLevelTextUseChangeColor = true;
				}
				if (itemDataBase is WeaponItemData)
				{
					WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(incId);
					int level = weaponDataByIncId.GetLevel();
					propMediumItemGrid.Level = weaponDataByIncId.GetResonanceLevel();
					propMediumItemGrid.BottomTextParameter = new object[1] { level };
				}
			}
			else
			{
				propMediumItemGrid.BottomText = CurrentSelectItem.SelectedCount.ToString();
			}
			ItemGridVariantSelect.Apply(propMediumItemGrid);
			ItemGridVariantSelect.SetSelected(bSelected: true);
		}
		OnItemSelectChange(CurrentSelectItem);
	}

	public void ClearSelectData()
	{
		CurrentSelectItem = null;
		RefreshCurrentSelectItemGrid();
	}

	public void SetItemSelectChangeCallBack(Action<ISelectedData> callBack)
	{
		OnItemSelectChange = callBack;
	}

	public void SetGetItemListFunction(Func<List<ItemDataBase>> func)
	{
		GetItemList = func;
	}

	public ISelectedData? GetCurrentSelectedData()
	{
		return CurrentSelectItem;
	}
}
