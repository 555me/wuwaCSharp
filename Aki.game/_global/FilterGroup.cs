using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using FilterDefine;
using UnrealEngine;

public class FilterGroup : UiPanelBase
{
	private enum ECompDefine
	{
		Title,
		SelectAllToggleRootItem,
		SelectAllToggle,
		Layout,
		FilterItem
	}

	private int RuleId;

	private FilterDefine.EFilterType FilterType = FilterDefine.EFilterType.Weapon;

	private Dictionary<int, string>? TempFilterDataMap;

	private TFilterItemToggleEvent? ToggleFunction;

	private TOnSelectAllEvent? OnSelectAllEvent;

	private int ConfigId;

	private int UniqueId;

	protected GenericLayoutNew<FilterItem>? Layout;

	protected Dictionary<int, string>? CurrentSelectedDataMap;

	private List<FilterItemData>? CurrentFilterItemArray;

	public FilterGroup(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUILayoutBase));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(SelectAllEvent));
		BtnBindInfo = list2;
	}

	private void SelectAllEvent(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			foreach (KeyValuePair<object, FilterItem> item in Layout.GetLayoutItemMap())
			{
				FilterItemData filterItemData = item.Key as FilterItemData;
				TempFilterDataMap[filterItemData.FilterId] = filterItemData.Content;
				OnSelectAllEvent?.Invoke(state, filterItemData.FilterId, filterItemData.Content);
			}
		}
		else if ((int)state == 0)
		{
			foreach (KeyValuePair<int, string> item2 in TempFilterDataMap)
			{
				OnSelectAllEvent?.Invoke(state, item2.Key, item2.Value);
			}
			ResetTempFilterDataMap();
		}
		RefreshGroupItem();
	}

	protected override void OnStart()
	{
		Layout = new GenericLayoutNew<FilterItem>(GetLayoutBase(3), InitFilterItem, GetItem(4));
	}

	private ILayoutItem<FilterItem> InitFilterItem(object tempData, UUIItem uiItem, int index)
	{
		FilterItemData filterItemData = (FilterItemData)tempData;
		FilterItem filterItem = new FilterItem(uiItem);
		filterItem.SetToggleFunction(FilterItemToggleEvent);
		bool bSelected = TempFilterDataMap.ContainsKey(filterItemData.FilterId);
		filterItem.ShowTemp(filterItemData, bSelected);
		return new LayoutItem<FilterItem>
		{
			Key = filterItemData,
			Value = filterItem
		};
	}

	private void FilterItemToggleEvent(EToggleState state, int filterId, string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			TempFilterDataMap[filterId] = name;
		}
		else
		{
			TempFilterDataMap.Remove(filterId);
		}
		RefreshSelectAllToggleState();
		ToggleFunction?.Invoke(state, filterId, name);
	}

	protected override void OnBeforeDestroy()
	{
	}

	public void SetToggleFunction(TFilterItemToggleEvent toggleFunction)
	{
		ToggleFunction = toggleFunction;
	}

	public void SetOnSelectAllFunction(TOnSelectAllEvent toggleFunction)
	{
		OnSelectAllEvent = toggleFunction;
	}

	private void InitConfigId()
	{
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(UniqueId);
		ConfigId = filterResultData.ConfigId;
	}

	private void InitCurrentFilterItemArray()
	{
		CurrentFilterItemArray = FilterModel.Instance.GetFilterItemDataList(RuleId, ConfigId);
	}

	private void SetFilterType()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable filterRuleConfig = FilterConfig.Instance.GetFilterRuleConfig(RuleId);
		FilterRule value = filterRuleConfig.Value;
		FilterType = (FilterDefine.EFilterType)value.FilterType;
	}

	private void InitTempFilterIdSet()
	{
		TempFilterDataMap = new Dictionary<int, string>();
		Dictionary<int, string> selectRuleDataById = FilterModel.Instance.GetFilterResultData(UniqueId).GetSelectRuleDataById(FilterType);
		if (selectRuleDataById == null)
		{
			return;
		}
		foreach (KeyValuePair<int, string> item in selectRuleDataById)
		{
			TempFilterDataMap[item.Key] = item.Value;
		}
	}

	public void AddCurrentSelectedFilterData()
	{
		foreach (FilterItemData item in CurrentFilterItemArray)
		{
			int filterId = item.FilterId;
			if (CurrentSelectedDataMap != null && CurrentSelectedDataMap.TryGetValue(filterId, out string value))
			{
				TempFilterDataMap[filterId] = value;
			}
		}
	}

	private void SetTitle()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable filterRuleConfig = FilterConfig.Instance.GetFilterRuleConfig(RuleId);
		UUIText? text = GetText(0);
		FilterRule value = filterRuleConfig.Value;
		text.ShowTextNew(value.Title);
	}

	private void InitFilter()
	{
		Layout.RebuildLayoutByDataNew(CurrentFilterItemArray);
	}

	private void SetSelectAll()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(ConfigId);
		UUIItem? item = GetItem(1);
		Filter value = filterConfig.Value;
		item.SetUIActive(value.IsSupportSelectAll);
	}

	public void RefreshSelectAllToggleState()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Filter value = FilterConfig.Instance.GetFilterConfig(ConfigId).Value;
		if (value.IsSupportSelectAll)
		{
			Nullable filterRuleConfig = FilterConfig.Instance.GetFilterRuleConfig(RuleId);
			int count = TempFilterDataMap.Count;
			FilterRule value2 = filterRuleConfig.Value;
			EToggleState val = (EToggleState)((count == value2.IdList().Length) ? 1 : 0);
			GetExtendToggle(2).SetToggleState(val, false, false, false);
		}
	}

	public void SetSelectedDataMap(Dictionary<int, string> data)
	{
		CurrentSelectedDataMap = data;
	}

	public void InitFilterSetData()
	{
		InitTempFilterIdSet();
		AddCurrentSelectedFilterData();
	}

	public void ShowTemp(int ruleId, int uniqueId)
	{
		RuleId = ruleId;
		UniqueId = uniqueId;
		InitConfigId();
		InitCurrentFilterItemArray();
		SetFilterType();
		InitFilterSetData();
		SetTitle();
		SetSelectAll();
		RefreshSelectAllToggleState();
		InitFilter();
	}

	public void RefreshGroupItem()
	{
		foreach (KeyValuePair<object, FilterItem> item in Layout.GetLayoutItemMap())
		{
			FilterItemData filterItemData = item.Key as FilterItemData;
			item.Value.SetToggleState(TempFilterDataMap.ContainsKey(filterItemData.FilterId));
		}
	}

	public Dictionary<int, string> GetTempFilterDataMap()
	{
		return TempFilterDataMap;
	}

	public void ResetTempFilterDataMap()
	{
		TempFilterDataMap.Clear();
	}

	public FilterDefine.EFilterType GetFilterType()
	{
		return FilterType;
	}
}
