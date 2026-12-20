using System;
using System.Collections;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using UnrealEngine;

public sealed class CommonDropDown<TData, T> : CommonDropDownBase
{
	private readonly Func<UUIItem, T, DropDownItemBase<TData>> CreateDropDownItem;

	private readonly Func<UUIItem, TitleItemBase<TData>> CreateTitleItem;

	private GenericLayoutNew<DropDownItemBase<TData>> Layout;

	private IReadOnlyList<T> DataList;

	private Action<int, T>? OnSelectCall;

	private Func<T, TData> GetDataFunction;

	private TitleItemBase<TData> TitleItem;

	public CommonDropDown(UUIItem sourceItem, Func<UUIItem, T, DropDownItemBase<TData>> createDropDownItem, Func<UUIItem, TitleItemBase<TData>> createTitleItem)
	{
		SourceItem = sourceItem;
		CreateDropDownItem = createDropDownItem;
		CreateTitleItem = createTitleItem;
	}

	protected override UUIItem? GetRootUiItem()
	{
		return Layout.GetRootUiItem();
	}

	protected override void OnStart()
	{
		Layout = new GenericLayoutNew<DropDownItemBase<TData>>(GetLayoutBase(2), InitItem, GetItem(3));
		Layout.BindLateUpdate(CalculateListPosition);
		GetItem(1).SetUIActive(false);
		TitleItem = CreateTitleItem(GetItem(4));
	}

	private LayoutItem<DropDownItemBase<TData>> InitItem(object data, UUIItem uiItem, int index)
	{
		DropDownItemBase<TData> dropDownItemBase = CreateDropDownItem(uiItem, (T)data);
		TData data2 = GetDataFunction((T)data);
		dropDownItemBase.ShowDropDownItemBase(data2, index);
		dropDownItemBase.SetToggleFunction(OnSelectChange);
		dropDownItemBase.SetCanExecuteFunction(CanExecuteFunction);
		return new LayoutItem<DropDownItemBase<TData>>
		{
			Key = index,
			Value = dropDownItemBase
		};
	}

	private void OnSelectChange(int selectedIndex)
	{
		int selectedIndex2 = SelectedIndex;
		SelectedIndex = selectedIndex;
		CancelLastSelect(selectedIndex2);
		HandleSelect();
		if (!DoNotSelectCall)
		{
			OnSelectCall?.Invoke(SelectedIndex, DataList[SelectedIndex]);
		}
	}

	protected override void OnBeforeDestroy()
	{
		Layout.UnBindLateUpdate();
		MaskButton?.Destroy();
		TitleItem.Destroy();
	}

	public void InitScroll(IReadOnlyList<T> dataList, Func<T, TData> getDataFunction, int defaultIndex = 0, bool triggerSelectCall = true)
	{
		DataList = dataList;
		GetDataFunction = getDataFunction;
		foreach (DropDownItemBase<TData> layoutItem in Layout.GetLayoutItemList())
		{
			layoutItem.SetToggleForce(bSelected: false);
		}
		SelectedIndex = -1;
		Layout.RebuildLayoutByDataNew((IList)dataList);
		SetSelectedIndex(defaultIndex, triggerSelectCall);
	}

	private void CancelLastSelect(int lastSelect)
	{
		if (lastSelect != -1)
		{
			Layout.GetLayoutItemByKey(lastSelect)?.SetToggle(bSelected: false);
		}
	}

	private void HandleSelect()
	{
		TData data = GetDataFunction(DataList[SelectedIndex]);
		DropDownItemBase<TData> layoutItemByIndex = Layout.GetLayoutItemByIndex(SelectedIndex);
		TitleItem.ShowTemp(data, layoutItemByIndex);
		HideDropList();
	}

	public void SetSelectedIndex(int index, bool triggerSelectCall = true)
	{
		DoNotSelectCall = !triggerSelectCall;
		Layout.GetLayoutItemByKey(index)?.SetToggle(bSelected: true);
		DoNotSelectCall = false;
	}

	public void SetOnSelectCall(Action<int, T> onSelectCall)
	{
		OnSelectCall = onSelectCall;
	}

	public DropDownItemBase<TData> GetDropDownItemObject(int index)
	{
		return Layout.GetLayoutItemByIndex(index);
	}

	public List<DropDownItemBase<TData>> GetDropDownItemList()
	{
		return Layout.GetLayoutItemList();
	}

	public void RefreshAllDropDownItem()
	{
		TData data = GetDataFunction(DataList[SelectedIndex]);
		DropDownItemBase<TData> layoutItemByIndex = Layout.GetLayoutItemByIndex(SelectedIndex);
		TitleItem.ShowTemp(data, layoutItemByIndex);
		Layout.RebuildLayoutByDataNew((IList)DataList);
	}
}
