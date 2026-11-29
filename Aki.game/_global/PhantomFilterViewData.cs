using System;
using System.Collections.Generic;

public class PhantomFilterViewData<T> : FilterViewData
{
	public Func<List<T>> GetFilteredDataListFunc;

	public EFilterSortGroupId GroupId;

	public Action? OnFilterViewClose;

	public PhantomFilterViewData(int uniqueId, EFilterSortGroupId groupId, Action? confirmFunction = null, Func<List<T>> getFilteredDataListFunc = null, Action? onFilterViewClose = null)
		: base(uniqueId, confirmFunction)
	{
		GroupId = groupId;
		GetFilteredDataListFunc = getFilteredDataListFunc;
		OnFilterViewClose = onFilterViewClose;
	}
}
