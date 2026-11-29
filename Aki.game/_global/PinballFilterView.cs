using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using FilterDefine;
using UnrealEngine;

public class PinballFilterView : UiViewBase
{
	private enum EComponent
	{
		ClearButton,
		ConfirmButton,
		Scroll,
		ScrollItem,
		Title
	}

	protected GenericScrollView<PinballFilterGroup>? Scroll;

	private FilterViewData? ViewData;

	public PinballFilterView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ResetView));
		num++;
		span2[num] = (1, new Action(SaveDataAndCloseView));
		BtnBindInfo = list2;
	}

	private void ResetView()
	{
		foreach (PinballFilterGroup scrollItem in Scroll.GetScrollItemList())
		{
			scrollItem.ResetTempFilterDataMap();
			scrollItem.RefreshGroupItem();
		}
	}

	private void SaveDataAndCloseView()
	{
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		foreach (KeyValuePair<object, PinballFilterGroup> item in Scroll.GetScrollItemMap())
		{
			Dictionary<int, string> tempFilterDataMap = item.Value.GetTempFilterDataMap();
			filterResultData.SetSelectRuleData((FilterDefine.EFilterType)item.Key, tempFilterDataMap);
		}
		ViewData.ConfirmFunction?.Invoke();
		CloseMe();
	}

	protected override void OnBeforeCreate()
	{
		ViewData = OpenParam as FilterViewData;
	}

	protected override void OnStart()
	{
		InitFilter();
	}

	private ILayoutItem<PinballFilterGroup> InitFilterGroup(object ruleId, UUIItem uiItem, int index)
	{
		PinballFilterGroup pinballFilterGroup = new PinballFilterGroup(uiItem);
		pinballFilterGroup.ShowTemp((int)ruleId, ViewData.UniqueId);
		FilterDefine.EFilterType filterType = pinballFilterGroup.GetFilterType();
		return new LayoutItem<PinballFilterGroup>
		{
			Key = filterType,
			Value = pinballFilterGroup
		};
	}

	protected override void OnBeforeDestroy()
	{
		Scroll.ClearChildren();
	}

	private void InitFilter()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Scroll = new GenericScrollView<PinballFilterGroup>(GetScrollViewWithScrollbar(2), InitFilterGroup, GetItem(3));
		FilterResultData filterResultData = FilterModel.Instance.GetFilterResultData(ViewData.UniqueId);
		Nullable filterConfig = FilterConfig.Instance.GetFilterConfig(filterResultData.ConfigId);
		GenericScrollView<PinballFilterGroup>? scroll = Scroll;
		Filter value = filterConfig.Value;
		scroll.RefreshByData(value.RuleList());
	}
}
