using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.InputView;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using FilterDefine;
using UnrealEngine;

public class VisionFilterView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum ECompDefine
	{
		Scroll,
		ClearButton,
		ConfirmButton,
		SearchScroller,
		InputBox
	}

	protected GenericScrollView<FilterGroup>? Scroll;

	protected GenericScrollView<FilterItem>? SearchScroll;

	private FilterViewData? ViewData;

	private string CurrentSearchingText = "";

	private Dictionary<int, string>? TempFilterDataMap;

	private Dictionary<int, int>? FilterVisionDataMap;

	private CommonSearchComponent? SearchComponent;

	private bool SearchingState;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action(ResetView));
		num++;
		span2[num] = (2, new Action(SaveDataAndCloseView));
		BtnBindInfo = list2;
	}

	private void OnClickClearSearchButton()
	{
		CurrentSearchingText = "";
		ShowViewBySearchState(searchState: false);
		foreach (FilterGroup scrollItem in Scroll.GetScrollItemList())
		{
			scrollItem.SetSelectedDataMap(TempFilterDataMap);
			scrollItem.InitFilterSetData();
			scrollItem.RefreshGroupItem();
			scrollItem.RefreshSelectAllToggleState();
		}
	}

	private void OnClickSearchButton(string content)
	{
		CurrentSearchingText = content;
		TempFilterDataMap.Clear();
		RefreshView();
	}

	protected override void OnStart()
	{
		ViewData = OpenParam as FilterViewData;
		InitScroller();
		SearchComponent = new CommonSearchComponent(GetItem(4), SearchResult, ResetSearch);
	}

	private void SearchResult(string content)
	{
		OnClickSearchButton(content);
	}

	private void ResetSearch()
	{
		OnClickClearSearchButton();
	}

	private void InitScroller()
	{
		Scroll = new GenericScrollView<FilterGroup>(GetScrollViewWithScrollbar(0), InitFilterGroup);
		SearchScroll = new GenericScrollView<FilterItem>(GetScrollViewWithScrollbar(3), InitFilterItem);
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
		if ((int)state == 1)
		{
			TempFilterDataMap[filterId] = name;
		}
		else
		{
			TempFilterDataMap.Remove(filterId);
		}
	}

	private ILayoutItem<FilterGroup> InitFilterGroup(object tempData, UUIItem uiItem, int index)
	{
		int ruleId = (int)tempData;
		FilterGroup filterGroup = new FilterGroup(uiItem);
		filterGroup.SetSelectedDataMap(TempFilterDataMap);
		filterGroup.SetToggleFunction(FilterItemToggleEvent);
		filterGroup.SetOnSelectAllFunction(FilterItemToggleEvent);
		filterGroup.ShowTemp(ruleId, ViewData.UniqueId);
		FilterDefine.EFilterType filterType = filterGroup.GetFilterType();
		return new LayoutItem<FilterGroup>
		{
			Key = filterType,
			Value = filterGroup
		};
	}

	private void RefreshScroll()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(filterResultData.ConfigId);
		GenericScrollView<FilterGroup>? scroll = Scroll;
		Filter value = filterConfig.Value;
		scroll.RefreshByData(value.RuleList());
		ShowViewBySearchState(searchState: false);
	}

	private void RefreshSearchScroller()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(filterResultData.ConfigId);
		List<FilterItemData> list = new List<FilterItemData>();
		Filter value = filterConfig.Value;
		int[] array = value.RuleList();
		foreach (int ruleId in array)
		{
			foreach (FilterItemData filterItemData in FilterModel.Instance.GetFilterItemDataList(ruleId, filterResultData.ConfigId))
			{
				if (filterItemData.Content.Contains(CurrentSearchingText))
				{
					list.Add(filterItemData);
				}
			}
		}
		foreach (FilterGroup scrollItem in Scroll.GetScrollItemList())
		{
			foreach (KeyValuePair<int, string> item in scrollItem.GetTempFilterDataMap())
			{
				TempFilterDataMap[item.Key] = item.Value;
			}
		}
		SearchScroll.RefreshByData(list);
		ShowViewBySearchState(searchState: true);
	}

	private void ShowViewBySearchState(bool searchState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetScrollViewWithScrollbar(0)).RootUIComp.Get().SetUIActive(!searchState);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(3)).RootUIComp.Get().SetUIActive(searchState);
		SearchingState = searchState;
	}

	private void ResetView()
	{
		TempFilterDataMap.Clear();
		if (!SearchingState)
		{
			foreach (FilterGroup scrollItem in Scroll.GetScrollItemList())
			{
				scrollItem.ResetTempFilterDataMap();
				scrollItem.RefreshGroupItem();
				scrollItem.RefreshSelectAllToggleState();
			}
			return;
		}
		foreach (FilterItem scrollItem2 in SearchScroll.GetScrollItemList())
		{
			scrollItem2.SetToggleState(bSelected: false);
		}
	}

	private void RefreshView()
	{
		if (StringUtils.IsEmpty(CurrentSearchingText))
		{
			RefreshScroll();
		}
		else
		{
			RefreshSearchScroller();
		}
	}

	private void SaveDataAndCloseView()
	{
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		filterResultData.ClearSelectRuleData();
		foreach (KeyValuePair<int, string> item in TempFilterDataMap)
		{
			if (FilterVisionDataMap.TryGetValue(item.Key, out var value))
			{
				filterResultData.AddSingleRuleData((FilterDefine.EFilterType)value, item.Key, item.Value);
			}
		}
		ViewData.ConfirmFunction?.Invoke();
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	protected override void OnBeforeShow()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		FilterVisionDataMap = new Dictionary<int, int>();
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		Filter value = FilterConfig.Instance.GetFilterConfig(filterResultData.ConfigId).Value;
		int[] array = value.RuleList();
		foreach (int num in array)
		{
			FilterRule value2 = FilterConfig.Instance.GetFilterRuleConfig(num).Value;
			FilterDefine.EFilterType filterType = (FilterDefine.EFilterType)value2.FilterType;
			foreach (FilterItemData filterItemData in FilterModel.Instance.GetFilterItemDataList(num, filterResultData.ConfigId))
			{
				FilterVisionDataMap[filterItemData.FilterId] = (int)filterType;
			}
		}
		TempFilterDataMap = new Dictionary<int, string>();
		Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> dictionary = filterResultData?.GetSelectRuleData();
		if (dictionary != null)
		{
			foreach (KeyValuePair<FilterDefine.EFilterType, Dictionary<int, string>> item in dictionary)
			{
				foreach (KeyValuePair<int, string> item2 in item.Value)
				{
					TempFilterDataMap[item2.Key] = item2.Value;
				}
			}
		}
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		SearchComponent.Destroy();
	}
}
