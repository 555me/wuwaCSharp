using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FilterSort.Sort.BaseSortGroup;

public class BaseSortGroup : UiPanelBase
{
	private enum ECompDefine
	{
		Layout,
		LayoutItem
	}

	private GenericLayoutNew<SortItem>? Layout;

	private (int, string)? TempSelect;

	private int ConfigId;

	private int UniqueId;

	private ESortDataType DataType = ESortDataType.Role;

	public BaseSortGroup(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILayoutBase));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Layout = new GenericLayoutNew<SortItem>(GetLayoutBase(0), InitSortItem, GetItem(1));
	}

	private ILayoutItem<SortItem> InitSortItem(object tempRuleId, UUIItem uiItem, int index)
	{
		int num = (int)tempRuleId;
		SortItem sortItem = new SortItem(uiItem);
		sortItem.SetToggleFunction(SortItemToggleEvent);
		sortItem.SetCanExecuteChange(CanExecuteChange);
		sortItem.ShowSortItem(num, DataType, TempSelect.Value.Item1 == num);
		return new LayoutItem<SortItem>
		{
			Key = num,
			Value = sortItem
		};
	}

	private void SortItemToggleEvent(int ruleId, string name)
	{
		ResetLastSelect();
		TempSelect = (ruleId, name);
	}

	private bool CanExecuteChange(int ruleId)
	{
		return TempSelect.Value.Item1 != ruleId;
	}

	protected override void OnBeforeDestroy()
	{
	}

	private void ResetLastSelect()
	{
		Layout.GetLayoutItemByKey(TempSelect.Value.Item1).SetToggleStateForce(bSelected: false);
	}

	private void InitConfigId()
	{
		SortResultData sortResultData = SortModel.Instance.GetSortResultData(UniqueId);
		ConfigId = sortResultData.ConfigId;
	}

	private void InitTempSelect()
	{
		SortViewBaseSort selectBaseSort = SortModel.Instance.GetSortResultData(UniqueId).GetSelectBaseSort();
		TempSelect = (selectBaseSort.RuleId, selectBaseSort.RuleName);
	}

	private void InitSort()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Sort value = SortConfig.Instance.GetSortConfig(ConfigId).Value;
		DataType = (ESortDataType)value.DataId;
		Layout.RebuildLayoutByDataNew(value.BaseSortList());
	}

	public void Init(int uniqueId)
	{
		UniqueId = uniqueId;
		InitConfigId();
		InitTempSelect();
		InitSort();
	}

	public void Reset()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Sort value = SortConfig.Instance.GetSortConfig(ConfigId).Value;
		int num = value.BaseSortList()[0];
		string sortRuleName = SortConfig.Instance.GetSortRuleName(num, DataType);
		TempSelect = (num, sortRuleName);
		foreach (KeyValuePair<object, SortItem> item in Layout.GetLayoutItemMap())
		{
			int num2 = (int)item.Key;
			item.Value.ShowSortItem(num2, DataType, num == num2);
		}
	}

	public (int, string)? GetTempSelect()
	{
		return TempSelect;
	}
}
