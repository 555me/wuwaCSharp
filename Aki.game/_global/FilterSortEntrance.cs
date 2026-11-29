using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FilterSortEntrance<T> : UiPanelBase
{
	private enum ECompDefine
	{
		FilterItem,
		SortItem
	}

	private FilterEntrance<T>? FilterEntrance;

	private SortEntrance<T>? SortEntrance;

	protected TUpdateDataListFunction<T> UpdateList;

	private readonly bool? DefaultIsAscending;

	public FilterSortEntrance(UUIItem uiItem, TUpdateDataListFunction<T> updateList, bool? defaultIsAscending = null)
	{
		UpdateList = updateList;
		DefaultIsAscending = defaultIsAscending;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		FilterEntrance = new FilterEntrance<T>(GetItem(0), UpdateList);
		SortEntrance = new SortEntrance<T>(GetItem(1), UpdateList);
		if (DefaultIsAscending.HasValue)
		{
			SortEntrance.SetSortToggleState(DefaultIsAscending.Value);
		}
	}

	public void UpdateData(EFilterSortGroupId groupId, List<T> dataList, params object[] parameters)
	{
		FilterEntrance.UpdateData(groupId, dataList, parameters);
		int uniqueIdByGroupId = FilterEntrance.GetUniqueIdByGroupId(groupId);
		SortEntrance.SetFilterUniqueId(uniqueIdByGroupId);
		SortEntrance.UpdateData(groupId, dataList, parameters);
		int uniqueIdByGroupId2 = SortEntrance.GetUniqueIdByGroupId(groupId);
		FilterEntrance.SetSortUniqueId(uniqueIdByGroupId2);
	}

	public void UpdateDataWithConfig(EFilterSortGroupId groupId, EFilterSortConfigId saveConfigId, List<T> dataList)
	{
		FilterEntrance.UpdateDataWithConfig(groupId, saveConfigId, dataList, "");
		int uniqueIdByGroupId = FilterEntrance.GetUniqueIdByGroupId(groupId);
		SortEntrance.SetFilterUniqueId(uniqueIdByGroupId);
		SortEntrance.UpdateDataWithConfig(groupId, saveConfigId, dataList, "");
		int uniqueIdByGroupId2 = SortEntrance.GetUniqueIdByGroupId(groupId);
		FilterEntrance.SetSortUniqueId(uniqueIdByGroupId2);
	}

	public void ClearData(EFilterSortGroupId groupId)
	{
		int uniqueIdByGroupId = FilterEntrance.GetUniqueIdByGroupId(groupId);
		FilterModel.Instance.ClearData(uniqueIdByGroupId);
		SortEntrance.DeleteUniqueIdByGroupId(groupId);
	}

	public UUIItem? GetFilterToggleItem()
	{
		return FilterEntrance?.GetFilterToggleItem();
	}

	protected override void OnBeforeDestroy()
	{
		FilterEntrance?.Destroy();
		FilterEntrance = null;
		SortEntrance?.Destroy();
		SortEntrance = null;
		base.OnBeforeDestroy();
	}
}
