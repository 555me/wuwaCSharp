using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public abstract class CommonSort
{
	protected bool IsInit;

	public void InitSortMap()
	{
		if (!IsInit)
		{
			IsInit = true;
			OnInitSortMap();
		}
	}

	protected abstract void OnInitSortMap();

	public abstract TSortResult? GetSortFunctionByRuleId(int ruleId);
}
public abstract class CommonSort<T> : CommonSort where T : Enum
{
	protected Dictionary<T, TSortResult> SortMap;

	public CommonSort()
	{
		SortMap = new Dictionary<T, TSortResult>();
	}

	public override TSortResult? GetSortFunctionByRuleId(int ruleId)
	{
		if (SortMap.TryGetValue(Unsafe.As<int, T>(ref ruleId), out TSortResult value))
		{
			return value;
		}
		return null;
	}
}
