using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class FilterChain<T>
{
	protected readonly Dictionary<EFilterType, HashSet<Filter<T>>> AllTypeFilters = new Dictionary<EFilterType, HashSet<Filter<T>>>();

	private readonly Dictionary<T, Filter<T>> TargetsWithFilter = new Dictionary<T, Filter<T>>();

	private readonly Dictionary<Filter<T>, HashSet<T>> FilterHoldTargets = new Dictionary<Filter<T>, HashSet<T>>();

	private readonly HashSet<T> TargetsPassed = new HashSet<T>();

	private readonly Stat AddTargetStat = Stat.Create("FilterChain.AddTarget", "", "");

	private readonly Stat AddFilterStat = Stat.Create("FilterChain.AddFilter", "", "");

	protected FilterChain()
	{
	}

	protected void Init()
	{
		EFilterType[] filterTypePriority = FilterTypeHelper.FilterTypePriority;
		foreach (EFilterType key in filterTypePriority)
		{
			AllTypeFilters[key] = new HashSet<Filter<T>>();
		}
		EventSystem.Instance.Add<object>(EEventName.FilterCriteriaChanged, OnFilterCriteriaChanged);
		FilterTypeHelper.TryCatchWrapper(OnInit, "[FilterChain] OnInit执行出错", GetType().Name);
	}

	protected virtual bool OnInit()
	{
		return true;
	}

	public void Cleanup()
	{
		foreach (HashSet<Filter<T>> value in AllTypeFilters.Values)
		{
			foreach (Filter<T> item in value)
			{
				item.Cleanup();
			}
			value.Clear();
		}
		AllTypeFilters.Clear();
		TargetsWithFilter.Clear();
		FilterHoldTargets.Clear();
		TargetsPassed.Clear();
		EventSystem.Instance.Remove<object>(EEventName.FilterCriteriaChanged, OnFilterCriteriaChanged);
		FilterTypeHelper.TryCatchWrapper(OnCleanup, "[FilterChain] OnCleanup执行出错", GetType().Name);
	}

	protected virtual bool OnCleanup()
	{
		return true;
	}

	public virtual void AddFilter(Filter<T> filter)
	{
		if (FilterHoldTargets.ContainsKey(filter))
		{
			Log.Instance.Warn((ELogModule)254, (ELogAuthor)73, "FilterChain中已经有了这个Filter，不需要重复添加", new ReadOnlySpan<(string, object)>(("Filter", (object)filter)));
			return;
		}
		AllTypeFilters[filter.FilterType].Add(filter);
		FilterHoldTargets[filter] = new HashSet<T>();
		for (int i = (int)(filter.FilterType + 1); i < FilterTypeHelper.FilterTypePriority.Length; i++)
		{
			foreach (Filter<T> item in AllTypeFilters[FilterTypeHelper.FilterTypePriority[i]])
			{
				HashSet<T> hashSet = FilterHoldTargets[item];
				foreach (T item2 in new List<T>(hashSet))
				{
					bool flag = filter.ExecuteCriteria(item2);
					if (flag == FilterTypeHelper.FilterResult[filter.FilterType])
					{
						hashSet.Remove(item2);
						TargetsWithFilter[item2] = filter;
						FilterHoldTargets[filter].Add(item2);
						TryModifyPassedTarget(item2, flag);
					}
				}
			}
		}
	}

	public virtual bool RemoveFilter(Filter<T> filter)
	{
		if (!AllTypeFilters[filter.FilterType].Remove(filter))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Filter", filter);
			buffer[1] = ("FilterType", filter.FilterType);
			buffer[2] = ("AllTypeFilters", AllTypeFilters);
			buffer[3] = ("FilterChain", this);
			instance.Warn((ELogModule)254, (ELogAuthor)73, "RemoveFilter失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		HashSet<T> hashSet = FilterHoldTargets[filter];
		FilterHoldTargets.Remove(filter);
		foreach (T item in hashSet)
		{
			if (FilterTypeHelper.FilterResult[filter.FilterType])
			{
				TryModifyPassedTarget(item, isAdd: false);
			}
			TargetsWithFilter.Remove(item);
			AddTarget(item, filter.FilterType);
		}
		return true;
	}

	public bool AddTarget(T target, EFilterType priority = EFilterType.Top)
	{
		bool flag = true;
		for (int i = (int)priority; i < FilterTypeHelper.FilterTypePriority.Length; i++)
		{
			foreach (Filter<T> item in AllTypeFilters[FilterTypeHelper.FilterTypePriority[i]])
			{
				flag = item.ExecuteCriteria(target);
				if (flag == FilterTypeHelper.FilterResult[item.FilterType])
				{
					TargetsWithFilter[target] = item;
					FilterHoldTargets[item].Add(target);
				}
			}
			if (TargetsWithFilter.ContainsKey(target))
			{
				break;
			}
		}
		if (!flag)
		{
			if (CreatureModel.Instance.EnableEntityLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Filter", TargetsWithFilter.GetValueOrDefault(target));
				buffer[1] = ("Target", target);
				instance.Info((ELogModule)254, (ELogAuthor)73, "FilterChain中的某个Normal Filter没有通过target筛选", (ReadOnlySpan<(string, object)>)buffer);
			}
			return false;
		}
		TryModifyPassedTarget(target, isAdd: true);
		return true;
	}

	public Filter<T>[] GetAllFilters()
	{
		int num = 0;
		foreach (HashSet<Filter<T>> value in AllTypeFilters.Values)
		{
			num = checked(num + value.Count);
		}
		if (num == 0)
		{
			return Array.Empty<Filter<T>>();
		}
		Filter<T>[] array = new Filter<T>[num];
		int num2 = 0;
		foreach (HashSet<Filter<T>> value2 in AllTypeFilters.Values)
		{
			value2.CopyTo(array, num2);
			num2 += value2.Count;
		}
		return array;
	}

	public bool RemoveTarget(T target)
	{
		bool flag = false;
		if (TargetsWithFilter.TryGetValue(target, out Filter<T> value))
		{
			if (!FilterHoldTargets[value].Remove(target))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("Filter", value);
				buffer[1] = ("Target", target);
				buffer[2] = ("TargetsPassed", TargetsPassed);
				buffer[3] = ("TargetsWithFilter", TargetsWithFilter);
				instance.Warn((ELogModule)254, (ELogAuthor)73, "[FilterChain] RemoveTarget，FilterHoldTargets和TargetsWithFilter不匹配", (ReadOnlySpan<(string, object)>)buffer);
			}
			flag = flag || TargetsWithFilter.Remove(target);
		}
		if (flag || TryModifyPassedTarget(target, isAdd: false))
		{
			return true;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("Target", target);
		buffer2[1] = ("TargetsPassed", TargetsPassed);
		buffer2[2] = ("TargetsWithFilter", TargetsWithFilter);
		instance2.Warn((ELogModule)254, (ELogAuthor)73, "[FilterChain] RemoveTarget失败，没有这个Target", (ReadOnlySpan<(string, object)>)buffer2);
		return false;
	}

	protected virtual void OnPassedTargetModified(T target, bool isAdd)
	{
	}

	private void OnFilterCriteriaChanged(object filterUnknown)
	{
		if (!(filterUnknown is Filter<T> filter))
		{
			return;
		}
		HashSet<T> hashSet = FilterHoldTargets[filter];
		FilterHoldTargets[filter] = new HashSet<T>();
		foreach (T item in hashSet)
		{
			TargetsWithFilter.Remove(item);
			AddTarget(item, filter.FilterType);
		}
	}

	private bool TryModifyPassedTarget(T target, bool isAdd)
	{
		if (isAdd)
		{
			if (!TargetsPassed.Contains(target))
			{
				TargetsPassed.Add(target);
				OnPassedTargetModified(target, isAdd: true);
				return true;
			}
		}
		else if (TargetsPassed.Remove(target))
		{
			OnPassedTargetModified(target, isAdd: false);
			return true;
		}
		return false;
	}
}
