using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FilterSort.Sort.AttributeSort;

public class AttributeSortGroup : UiPanelBase
{
	private enum ECompDefine
	{
		Title,
		Layout,
		LayoutItem
	}

	private GenericLayoutNew<SortItem>? Layout;

	private readonly Dictionary<int, string> TempSelectMap = new Dictionary<int, string>();

	private int ConfigId;

	private int UniqueId;

	private ESortDataType DataType = ESortDataType.Role;

	private int LimitNum;

	public AttributeSortGroup(UUIItem uiItem)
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
		Layout = new GenericLayoutNew<SortItem>(GetLayoutBase(1), InitSortItem, GetItem(2));
	}

	private ILayoutItem<SortItem> InitSortItem(object tempRuleId, UUIItem uiItem, int index)
	{
		int num = (int)tempRuleId;
		SortItem sortItem = new SortItem(uiItem);
		sortItem.SetToggleFunction(SortItemToggleEvent);
		sortItem.SetCanExecuteChange(CanExecuteChange);
		int num2 = FindSortIndex(num);
		sortItem.ShowSortItem(num, DataType, num2 + 1);
		return new LayoutItem<SortItem>
		{
			Key = num,
			Value = sortItem
		};
	}

	private void SortItemToggleEvent(EToggleState state, int ruleId, string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			TempSelectMap.Add(ruleId, name);
		}
		else
		{
			TempSelectMap.Remove(ruleId);
			CancelSortIndex(ruleId);
		}
		RefreshSortIndex();
		SetTitle();
	}

	private bool CanExecuteChange()
	{
		if (LimitNum == 0)
		{
			return true;
		}
		return TempSelectMap.Count < LimitNum;
	}

	protected override void OnBeforeDestroy()
	{
	}

	private int FindSortIndex(int ruleId)
	{
		int num = 0;
		foreach (int key in TempSelectMap.Keys)
		{
			if (key == ruleId)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	private void CancelSortIndex(int ruleId)
	{
		Layout.GetLayoutItemByKey(ruleId).RefreshIndex(0);
	}

	private void RefreshSortIndex()
	{
		int num = 0;
		foreach (int key in TempSelectMap.Keys)
		{
			Layout.GetLayoutItemByKey(key).RefreshIndex(num + 1);
			num++;
		}
	}

	private void InitConfigId()
	{
		SortResultData sortResultData = SortModel.Instance.GetSortResultData(UniqueId);
		ConfigId = sortResultData.ConfigId;
	}

	private void InitTempSelectList()
	{
		Dictionary<int, string> selectAttributeSort = SortModel.Instance.GetSortResultData(UniqueId).GetSelectAttributeSort();
		if (selectAttributeSort == null)
		{
			return;
		}
		foreach (KeyValuePair<int, string> item in selectAttributeSort)
		{
			TempSelectMap.Add(item.Key, item.Value);
		}
	}

	private void InitSort()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Sort value = SortConfig.Instance.GetSortConfig(ConfigId).Value;
		LimitNum = value.LimitNum;
		DataType = (ESortDataType)value.DataId;
		Layout.RebuildLayoutByDataNew(value.AttributeSortList());
	}

	private void SetTitle()
	{
		UUIText text = GetText(0);
		if (LimitNum == 0)
		{
			LguiUtil.Instance.SetLocalText(text, "AttributeSortName");
			return;
		}
		LguiUtil.Instance.SetLocalText(text, "AttributeSortLimitName", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { TempSelectMap.Count, LimitNum }));
	}

	public void Init(int uniqueId)
	{
		UniqueId = uniqueId;
		InitConfigId();
		InitTempSelectList();
		InitSort();
		SetTitle();
	}

	public void Reset()
	{
		TempSelectMap.Clear();
		foreach (KeyValuePair<object, SortItem> item in Layout.GetLayoutItemMap())
		{
			int ruleId = (int)item.Key;
			item.Value.ShowSortItem(ruleId, DataType, 0);
		}
		SetTitle();
	}

	public Dictionary<int, string> GetTempSelectMap()
	{
		return TempSelectMap;
	}
}
