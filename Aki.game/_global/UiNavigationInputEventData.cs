using System;
using System.Collections.Generic;
using UnrealEngine;

public class UiNavigationInputEventData : IStaticVariableResetter
{
	protected static int CurrentMaxEventId;

	protected static List<int> EmptyEventIdList;

	protected static Dictionary<int, Dictionary<TsUiNavigationBehaviorListener, int>> InUseInputEventDataMap;

	static UiNavigationInputEventData()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CurrentMaxEventId = 999;
		EmptyEventIdList = new List<int>();
		InUseInputEventDataMap = new Dictionary<int, Dictionary<TsUiNavigationBehaviorListener, int>>();
	}

	public static void ResetStaticDefaultValue()
	{
		CurrentMaxEventId = 999;
		EmptyEventIdList = null;
		InUseInputEventDataMap = null;
	}

	public static int ActivateInputEventDataOnce()
	{
		return CurrentMaxEventId;
	}

	public static int CreateInputEventData(int configId, TsUiNavigationBehaviorListener listener)
	{
		if (!InUseInputEventDataMap.TryGetValue(configId, out Dictionary<TsUiNavigationBehaviorListener, int> value))
		{
			value = new Dictionary<TsUiNavigationBehaviorListener, int>();
			InUseInputEventDataMap[configId] = value;
		}
		if (value.TryGetValue(listener, out var value2))
		{
			return value2;
		}
		if (EmptyEventIdList.Count > 0)
		{
			value2 = EmptyEventIdList[0];
			EmptyEventIdList.RemoveAt(0);
			value[listener] = value2;
		}
		else
		{
			int num = CurrentMaxEventId++;
			value2 = (value[listener] = num);
		}
		return value2;
	}

	public static int RecycleInputEventData(int configId, TsUiNavigationBehaviorListener listener)
	{
		if (!InUseInputEventDataMap.TryGetValue(configId, out Dictionary<TsUiNavigationBehaviorListener, int> value) || !value.ContainsKey(listener))
		{
			return 999;
		}
		if (value.TryGetValue(listener, out var value2))
		{
			value.Remove(listener);
			EmptyEventIdList.Add(value2);
			return value2;
		}
		return 999;
	}

	public static List<int> TryClearUnValidData()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, Dictionary<TsUiNavigationBehaviorListener, int>> item in InUseInputEventDataMap)
		{
			Dictionary<TsUiNavigationBehaviorListener, int> value = item.Value;
			List<(TsUiNavigationBehaviorListener, int)> list2 = new List<(TsUiNavigationBehaviorListener, int)>();
			foreach (KeyValuePair<TsUiNavigationBehaviorListener, int> item2 in value)
			{
				TsUiNavigationBehaviorListener key = item2.Key;
				int value2 = item2.Value;
				if (!((UnrealObject)key).IsValid() || !key.GetNavigationComponent().IsActive())
				{
					list2.Add((key, value2));
				}
			}
			foreach (var item3 in list2)
			{
				value.Remove(item3.Item1);
				EmptyEventIdList.Add(item3.Item2);
				list.Add(item3.Item2);
			}
		}
		return list;
	}
}
