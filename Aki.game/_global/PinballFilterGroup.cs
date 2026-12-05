using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using FilterDefine;
using UnrealEngine;

public class PinballFilterGroup : UiPanelBase
{
	private enum EPinballFilterGroupComponent
	{
		Title,
		Layout,
		FilterItem
	}

	private int RuleId;

	private FilterDefine.EFilterType FilterType = FilterDefine.EFilterType.Weapon;

	private Dictionary<int, string>? TempFilterDataMap;

	private TFilterItemToggleEvent? ToggleFunction;

	private int ConfigId;

	private int UniqueId;

	protected GenericLayoutNew<PinballFilterItem>? Layout;

	protected Dictionary<int, string>? CurrentSelectedDataMap;

	private List<FilterItemData>? CurrentFilterItemArray;

	public PinballFilterGroup(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayoutNew<PinballFilterItem>(GetLayoutBase(1), InitFilterItem, GetItem(2));
	}

	private ILayoutItem<PinballFilterItem> InitFilterItem(object tempData, UUIItem uiItem, int index)
	{
		FilterItemData filterItemData = (FilterItemData)tempData;
		PinballFilterItem pinballFilterItem = new PinballFilterItem(uiItem);
		pinballFilterItem.SetToggleFunction(FilterItemToggleEvent);
		bool bSelected = TempFilterDataMap.ContainsKey(filterItemData.FilterId);
		pinballFilterItem.ShowTemp(filterItemData, bSelected);
		return new LayoutItem<PinballFilterItem>
		{
			Key = filterItemData,
			Value = pinballFilterItem
		};
	}

	private void FilterItemToggleEvent(EToggleState state, int filterId, string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 1)
		{
			TempFilterDataMap[filterId] = name;
		}
		else
		{
			TempFilterDataMap.Remove(filterId);
		}
		ToggleFunction?.Invoke(state, filterId, name);
	}

	protected override void OnBeforeDestroy()
	{
	}

	public void SetToggleFunction(TFilterItemToggleEvent toggleFunction)
	{
		ToggleFunction = toggleFunction;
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
		InitFilter();
	}

	public void RefreshGroupItem()
	{
		foreach (KeyValuePair<object, PinballFilterItem> item in Layout.GetLayoutItemMap())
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
