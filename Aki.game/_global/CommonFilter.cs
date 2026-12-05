using System;
using System.Collections.Generic;
using FilterDefine;

public abstract class CommonFilter
{
	protected Dictionary<FilterDefine.EFilterType, TFilterConfig> FilterMap;

	private bool IsInit;

	public CommonFilter()
	{
		FilterMap = new Dictionary<FilterDefine.EFilterType, TFilterConfig>();
	}

	public void InitFilterMap()
	{
		if (!IsInit)
		{
			IsInit = true;
			OnInitFilterMap();
		}
	}

	public TFilterConfig? GetFilterFunction(FilterDefine.EFilterType filterType)
	{
		if (FilterMap.TryGetValue(filterType, out TFilterConfig value))
		{
			return value;
		}
		return null;
	}

	protected abstract void OnInitFilterMap();

	public virtual TDefaultFilter[] DefaultFilterList()
	{
		return Array.Empty<TDefaultFilter>();
	}
}
