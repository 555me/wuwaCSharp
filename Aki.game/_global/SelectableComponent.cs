using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SelectableComponent<T> : UiPanelBase where T : ItemDataBase
{
	protected LoopScrollView<SelectablePropMediumItemGrid, SelectablePropData>? LoopScrollView;

	protected SelectableComponentData? Data;

	protected List<ISelectedData> SelectedDataList = new List<ISelectedData>();

	protected List<T>? ItemDataList;

	protected ISelectedData? LastAddData;

	protected SelectablePropData? LastSelectedPropData;

	protected int MaxSize = 20;

	protected SelectableExpData? SelectableExpData;

	protected ISelectedData? FirstOperationData;

	protected CommonIntensifyPropExpData? ExpData;

	protected int LastSelectedIndex;

	protected bool OnlyGold;

	protected bool IsSelectFrameFollowClick => Data?.IsSelectFrameFollowClick ?? false;

	public void InitLoopScroller(UUILoopScrollViewComponent loopComponent, UUIItem templateActor, SelectableComponentData data)
	{
		AActor owner = ((UActorComponent)templateActor).GetOwner();
		LoopScrollView = new LoopScrollView<SelectablePropMediumItemGrid, SelectablePropData>(loopComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
		SetData(data);
	}

	protected void SetData(SelectableComponentData data)
	{
		Data = data;
	}

	public void SetExpData(CommonIntensifyPropExpData expData)
	{
		SelectableExpData = global::SelectableExpData.PhraseData(expData);
	}

	public void SetMaxSize(int size)
	{
		MaxSize = size;
	}

	public void SetOnlyGold(bool onlyGold)
	{
		OnlyGold = onlyGold;
	}

	public void UpdateComponent(List<T> itemDataBaseList, List<ISelectedData> selectedDataList, CommonIntensifyPropExpData? expData = null)
	{
		InitSelectedData(selectedDataList);
		if (expData != null)
		{
			ExpData = expData;
			SetExpData(expData);
			UpdateExp();
		}
	}

	public void RefreshPartByIndex(int index)
	{
		LoopScrollView.RefreshGridProxy(index);
	}

	public void RefreshAllByDisplay()
	{
		LoopScrollView.RefreshAllGridProxies();
	}

	private void InitSelectedData(List<ISelectedData> selectedDataList)
	{
		if (selectedDataList != null)
		{
			SelectedDataList = selectedDataList;
		}
		else
		{
			SelectedDataList = new List<ISelectedData>();
		}
		if (Data.IsSingleSelected && selectedDataList != null && selectedDataList.Count > 0)
		{
			SetLastAddData(selectedDataList[0]);
		}
	}

	public List<ISelectedData> GetCurrentSelectedData()
	{
		return SelectedDataList;
	}

	public void UpdateDataList(List<T> dataList)
	{
		ItemDataList = dataList;
		LoopScrollView.ReloadProxyData(GetPropScrollViewData, ItemDataList.Count);
		if (ItemDataList.Count > 0)
		{
			LoopScrollView.ScrollToGridIndex(LastSelectedIndex);
		}
	}

	public void RefreshByData(List<T> dataList, bool keepContentPosition = false, Action? callBack = null)
	{
		ItemDataList = dataList;
		List<SelectablePropData> list = new List<SelectablePropData>();
		foreach (T itemData in ItemDataList)
		{
			SelectablePropData selectablePropData = SelectablePropDataUtil.GetSelectablePropData(itemData);
			if (selectablePropData != null)
			{
				int selectedDataCount = GetSelectedDataCount(selectablePropData);
				selectablePropData.SelectedCount = selectedDataCount;
				selectablePropData.OnlyGold = OnlyGold;
				selectablePropData.IsSelectFrameFollowClick = IsSelectFrameFollowClick;
				list.Add(selectablePropData);
			}
		}
		LoopScrollView.RefreshByData(list, keepContentPosition, callBack);
	}

	public void UpdateChangeItemSelectList()
	{
		Data.OnChangeSelectedFunction?.Invoke(SelectedDataList, SelectableExpData);
	}

	private SelectablePropData GetPropScrollViewData(int gridIndex)
	{
		SelectablePropData selectablePropData = SelectablePropDataUtil.GetSelectablePropData(ItemDataList[gridIndex]);
		if (selectablePropData == null)
		{
			return new SelectablePropData();
		}
		int selectedDataCount = GetSelectedDataCount(selectablePropData);
		selectablePropData.SelectedCount = selectedDataCount;
		selectablePropData.OnlyGold = OnlyGold;
		selectablePropData.IsSelectFrameFollowClick = IsSelectFrameFollowClick;
		return selectablePropData;
	}

	public ISelectedData? GetFirstOperationItem()
	{
		return FirstOperationData;
	}

	public void SetFirstOperationData(ISelectedData data)
	{
		FirstOperationData = data;
	}

	protected override void OnBeforeDestroy()
	{
	}

	protected virtual SelectablePropMediumItemGrid InitItem()
	{
		SelectablePropMediumItemGrid selectablePropMediumItemGrid = new SelectablePropMediumItemGrid();
		selectablePropMediumItemGrid.BindLongPress(LongPressButtonItem.ELongPressConfigId.LongPressOne, (bool _1, ItemGridBase _2, object? _3) =>
		{
			AddFunction(_1, _2, _3);
		}, CanItemLongPress);
		selectablePropMediumItemGrid.BindReduceLongPress((bool _1, MediumItemGrid _2, object _3) =>
		{
			ReduceFunction(_1, _2, _3);
		});
		selectablePropMediumItemGrid.BindAfterApply(OnAfterApplyMediumItemGrid);
		selectablePropMediumItemGrid.BindOnCanExecuteChange(OnCanExecuteChange);
		return selectablePropMediumItemGrid;
	}

	protected void OnAfterApplyMediumItemGrid(SelectablePropMediumItemGrid selectablePropMediumItemGrid)
	{
	}

	protected bool OnCanExecuteChange(object? data, bool isForceSelected, EToggleState state)
	{
		if (!(data is SelectablePropData propData))
		{
			return false;
		}
		return CanAddMaterial(propData);
	}

	protected bool CanItemLongPress(ItemGridBase itemGrid, object? data)
	{
		if (!(data is SelectablePropData propData))
		{
			return false;
		}
		return CanAddMaterial(propData);
	}

	protected bool AddFunction(bool isShortPress, ItemGridBase itemGrid, object? data)
	{
		if (!(data is SelectablePropData selectablePropData))
		{
			return false;
		}
		EventSystem.Instance.Emit(EEventName.OnSelectItemAdd, selectablePropData.ItemId, selectablePropData.IncId);
		MoveSelectFrameTo(selectablePropData);
		SetPrevPropItemSelectedState(selectablePropData);
		if (!CanAddMaterial(selectablePropData, isShowTip: true))
		{
			return false;
		}
		if (Data.IsSingleSelected)
		{
			DeleteLastData(selectablePropData);
			CancelPropItemSelected(selectablePropData);
		}
		SetLastAddData(selectablePropData);
		AddData(selectablePropData);
		UpdateExp();
		OnChangeItemSelectList();
		if (!(itemGrid is SelectablePropMediumItemGrid selectablePropMediumItemGrid))
		{
			return false;
		}
		ISelectedData selectedData = GetSelectedData(selectablePropData);
		if (selectedData != null)
		{
			selectablePropData.SelectedCount = selectedData.SelectedCount;
		}
		selectablePropMediumItemGrid.RefreshCostCount();
		CSharpScript.Game.Module.Common.MediumItemGrid.LongPressButton reduceButton = new CSharpScript.Game.Module.Common.MediumItemGrid.LongPressButton
		{
			IsVisible = (selectablePropData.SelectedCount > 0),
			LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
		};
		SelectableComponentData? data2 = Data;
		if (data2 != null && data2.IsNumSelectable)
		{
			selectablePropMediumItemGrid.SetReduceButton(reduceButton);
		}
		RefreshSelectFrame(selectablePropMediumItemGrid, selectablePropData.SelectedCount > 0);
		return true;
	}

	protected bool ReduceFunction(bool isShortPress, MediumItemGrid mediumItemGrid, object? data)
	{
		if (!(data is SelectablePropData selectablePropData))
		{
			return false;
		}
		MoveSelectFrameTo(selectablePropData);
		SetPrevPropItemSelectedState(selectablePropData);
		ISelectedData selectedData = GetSelectedData(selectablePropData);
		if (selectedData == null)
		{
			return false;
		}
		int selectedCount = selectedData.SelectedCount;
		if (selectedCount == 0)
		{
			return false;
		}
		if (--selectedCount <= 0)
		{
			RemoveSelectedData(selectablePropData);
		}
		else
		{
			selectedData.SelectedCount = selectedCount;
		}
		selectablePropData.SelectedCount = selectedCount;
		if (Data.OtherFunction != null)
		{
			Data.OtherFunction();
		}
		UpdateExp();
		OnChangeItemSelectList();
		if (!(mediumItemGrid is SelectablePropMediumItemGrid selectablePropMediumItemGrid))
		{
			return false;
		}
		selectablePropMediumItemGrid.RefreshCostCount();
		RefreshSelectFrame(selectablePropMediumItemGrid, selectedCount > 0);
		CSharpScript.Game.Module.Common.MediumItemGrid.LongPressButton reduceButton = new CSharpScript.Game.Module.Common.MediumItemGrid.LongPressButton
		{
			IsVisible = (selectablePropData.SelectedCount > 0),
			LongPressConfigId = LongPressButtonItem.ELongPressConfigId.LongPressOne
		};
		SelectableComponentData? data2 = Data;
		if (data2 != null && data2.IsNumSelectable)
		{
			selectablePropMediumItemGrid.SetReduceButton(reduceButton);
		}
		return true;
	}

	protected void MoveSelectFrameTo(SelectablePropData propData)
	{
		if (IsSelectFrameFollowClick)
		{
			int loopScrollViewIndex = GetLoopScrollViewIndex(propData.IncId, propData.ItemId);
			if (loopScrollViewIndex >= 0)
			{
				LoopScrollView.SelectGridProxy(loopScrollViewIndex, fireEvent: true);
			}
		}
	}

	protected void RefreshSelectFrame(SelectablePropMediumItemGrid grid, bool isSelected)
	{
		if (!IsSelectFrameFollowClick)
		{
			grid.SetSelected(isSelected, bForce: true);
		}
	}

	protected void SetPrevPropItemSelectedState(SelectablePropData propData)
	{
		if (!IsSelectFrameFollowClick && LastSelectedPropData != null && !IsSameLastAddItemData(propData) && LastAddData != null)
		{
			int loopScrollViewIndex = GetLoopScrollViewIndex(LastAddData.IncId, LastAddData.ItemId);
			if (loopScrollViewIndex >= 0 && LoopScrollView.IsGridDisplaying(loopScrollViewIndex))
			{
				LoopScrollView.UnsafeGetGridProxy(loopScrollViewIndex)?.OnDeselected(fireEvent: false);
			}
		}
	}

	protected virtual bool CanAddMaterial(SelectablePropData propData, bool isShowTip = false)
	{
		if (propData.GetIsLock())
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsById("WeaponLockTipsText");
			}
			return false;
		}
		SelectableExpData? selectableExpData = SelectableExpData;
		if (selectableExpData != null && selectableExpData.IsInMax())
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsById("WeaponAddExpTipsText");
			}
			return false;
		}
		ISelectedData selectedData = GetSelectedData(propData);
		if (selectedData != null && selectedData.SelectedCount > 0 && selectedData.SelectedCount == propData.Count)
		{
			return false;
		}
		if (selectedData == null && SelectedDataList.Count >= MaxSize && !Data.IsSingleSelected)
		{
			if (isShowTip)
			{
				ScrollingTipsController.Instance.ShowTipsById("WeaponFullMaterialText");
			}
			return false;
		}
		if (Data.CheckIfCanAddFunction != null && !Data.CheckIfCanAddFunction(SelectedDataList, propData.IncId, propData.ItemId, 1))
		{
			return false;
		}
		return true;
	}

	private bool IsSameLastAddItemData(ISelectedData selectedData)
	{
		if (LastAddData == null)
		{
			return false;
		}
		int incId = selectedData.IncId;
		if (incId > 0)
		{
			return LastAddData.IncId == incId;
		}
		return LastAddData.ItemId == selectedData.ItemId;
	}

	public int GetLoopScrollViewIndex(int incId, int configId)
	{
		if (incId > 0 || configId > 0)
		{
			int i = 0;
			for (int count = ItemDataList.Count; i < count; i++)
			{
				T val = ItemDataList[i];
				if (incId > 0)
				{
					if (val.GetUniqueId() == incId)
					{
						return i;
					}
				}
				else if (val.GetConfigId() == configId)
				{
					return i;
				}
			}
		}
		return -1;
	}

	protected void DeleteLastData(SelectablePropData propData)
	{
		if (!IsSameLastAddItemData(propData))
		{
			RemoveSelectedData(LastAddData);
		}
	}

	private void RemoveSelectedData(ISelectedData selectedData)
	{
		if (selectedData != null)
		{
			int incId = selectedData.IncId;
			if (incId > 0)
			{
				RemoveSelectedDataByIncId(incId);
			}
			else
			{
				RemoveSelectedDataByConfigId(selectedData.ItemId);
			}
		}
	}

	protected void RemoveSelectedDataByIncId(int incId)
	{
		for (int i = 0; i < SelectedDataList.Count; i++)
		{
			ISelectedData selectedData = SelectedDataList[i];
			if (selectedData.IncId == incId)
			{
				selectedData.SelectedCount = 0;
				SelectedDataList.RemoveAt(i);
				break;
			}
		}
	}

	private void RemoveSelectedDataByConfigId(int configId)
	{
		for (int i = 0; i < SelectedDataList.Count; i++)
		{
			ISelectedData selectedData = SelectedDataList[i];
			if (selectedData.ItemId == configId)
			{
				selectedData.SelectedCount = 0;
				SelectedDataList.RemoveAt(i);
				break;
			}
		}
	}

	protected void CancelPropItemSelected(SelectablePropData propData)
	{
		if (LastAddData == null || IsSameLastAddItemData(propData))
		{
			return;
		}
		int loopScrollViewIndex = GetLoopScrollViewIndex(LastAddData.IncId, LastAddData.ItemId);
		if (loopScrollViewIndex >= 0 && LoopScrollView.IsGridDisplaying(loopScrollViewIndex))
		{
			SelectablePropMediumItemGrid selectablePropMediumItemGrid = LoopScrollView.UnsafeGetGridProxy(loopScrollViewIndex);
			if (selectablePropMediumItemGrid != null)
			{
				selectablePropMediumItemGrid.Clear();
				RefreshSelectFrame(selectablePropMediumItemGrid, isSelected: false);
				selectablePropMediumItemGrid.SetReduceButton(null);
			}
		}
	}

	private void SetLastAddData(ISelectedData selectedData)
	{
		LastAddData = selectedData;
		if (selectedData is SelectablePropData lastSelectedPropData)
		{
			LastSelectedPropData = lastSelectedPropData;
		}
	}

	protected void AddData(SelectablePropData propData)
	{
		ISelectedData selectedData = GetSelectedData(propData);
		if (selectedData == null)
		{
			SelectedDataList.Add(propData);
			propData.SelectedCount++;
		}
		else
		{
			AddSelectedData(selectedData);
		}
		if (Data.OtherFunction != null)
		{
			Data.OtherFunction();
		}
	}

	private void AddSelectedData(ISelectedData selectedData)
	{
		int count = SelectedDataList.Count;
		for (int i = 0; i < count; i++)
		{
			ISelectedData selectedData2 = SelectedDataList[i];
			if (selectedData2.IncId == 0 && selectedData2.ItemId == selectedData.ItemId)
			{
				selectedData2.SelectedCount++;
				return;
			}
		}
		SelectedDataList.Add(selectedData);
	}

	protected ISelectedData? GetSelectedData(ISelectedData selectedData)
	{
		if (selectedData == null)
		{
			return null;
		}
		int incId = selectedData.IncId;
		if (incId > 0)
		{
			foreach (ISelectedData selectedData2 in SelectedDataList)
			{
				if (selectedData2.IncId == incId)
				{
					return selectedData2;
				}
			}
			return null;
		}
		int itemId = selectedData.ItemId;
		if (itemId > 0)
		{
			foreach (ISelectedData selectedData3 in SelectedDataList)
			{
				if (selectedData3.ItemId == itemId)
				{
					return selectedData3;
				}
			}
		}
		return null;
	}

	private int GetSelectedDataCount(ISelectedData selectedData)
	{
		return GetSelectedData(selectedData)?.SelectedCount ?? 0;
	}

	protected void UpdateExp()
	{
		if (ExpData?.GetItemExpFunction == null)
		{
			return;
		}
		int num = 0;
		foreach (ISelectedData selectedData in SelectedDataList)
		{
			num += ExpData.GetItemExpFunction(selectedData) * selectedData.SelectedCount;
		}
		SelectableExpData.UpdateExp(num);
	}

	private void OnChangeItemSelectList()
	{
		UpdateChangeItemSelectList();
	}

	public UUIItem? GetGridByDisplayIndex(int index)
	{
		return LoopScrollView?.GetGridByDisplayIndex(index);
	}
}
