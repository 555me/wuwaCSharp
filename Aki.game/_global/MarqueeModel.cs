using System;
using System.Collections.Generic;
using CSharpScript.Game.Common;

[Model(0)]
public class MarqueeModel : ModelBase
{
	private TimerHandle? TimerIdInternal;

	private MarqueeData? CurMarqueeInternal;

	private List<MarqueeData> MarqueeQueueInternal = new List<MarqueeData>();

	private Dictionary<string, MarqueeStorageData> SeverMarqueeStorageDataMap = new Dictionary<string, MarqueeStorageData>();

	private readonly Dictionary<string, MarqueeStorageData> ClientMarqueeStorageDataMap = new Dictionary<string, MarqueeStorageData>();

	private static MarqueeModel? _Instance;

	public TimerHandle? TimerId
	{
		get
		{
			return TimerIdInternal;
		}
		set
		{
			TimerIdInternal = value;
		}
	}

	public MarqueeData? CurMarquee
	{
		get
		{
			return CurMarqueeInternal;
		}
		set
		{
			CurMarqueeInternal = value;
		}
	}

	public List<MarqueeData> MarqueeQueue => MarqueeQueueInternal;

	public static MarqueeModel Instance => _Instance;

	protected override bool OnClear()
	{
		RemoveAllMarqueeData();
		SeverMarqueeStorageDataMap.Clear();
		ClientMarqueeStorageDataMap.Clear();
		if (TimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
			TimerId = null;
		}
		return true;
	}

	public void InitMarqueeStorageDataMap()
	{
		SeverMarqueeStorageDataMap = LocalStorage.GetPlayer<Dictionary<string, MarqueeStorageData>>(ELocalStoragePlayerKey.MarqueeScrollingMap) ?? new Dictionary<string, MarqueeStorageData>();
	}

	public void AddOrUpdateMarqueeDate(MarqueeData data)
	{
		if (!data.IsClientMarquee && !data.CheckPlatformAndChannelIfShow())
		{
			return;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (data.EndTime <= serverTime || GetScrollingTime(data) >= data.ScrollTimes)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < MarqueeQueueInternal.Count; i++)
		{
			if (MarqueeQueueInternal[i].Id == data.Id)
			{
				num = i;
			}
		}
		if (num >= 0)
		{
			MarqueeQueueInternal[num] = data;
			if (num == 0)
			{
				CurMarqueeInternal = data;
			}
		}
		else
		{
			MarqueeQueueInternal.Add(data);
		}
		AddOrUpdateMarqueeStorageData(data);
		CleanMarqueeStorageDataMap(serverTime);
		SaveMarqueeStorageDataMap();
	}

	public void CleanMarqueeStorageDataMap(double serverTime)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, MarqueeStorageData> item in SeverMarqueeStorageDataMap)
		{
			if (item.Value.EndTime <= serverTime)
			{
				list.Add(item.Key);
			}
		}
		foreach (string item2 in list)
		{
			SeverMarqueeStorageDataMap.Remove(item2);
		}
		list.Clear();
		foreach (KeyValuePair<string, MarqueeStorageData> item3 in ClientMarqueeStorageDataMap)
		{
			if (item3.Value.EndTime <= serverTime)
			{
				list.Add(item3.Key);
			}
		}
		foreach (string item4 in list)
		{
			ClientMarqueeStorageDataMap.Remove(item4);
		}
	}

	public void UpdateMarqueeStorageDataByDate(MarqueeData data)
	{
		MarqueeStorageData marqueeStorageData = GetMarqueeStorageData(data);
		if (marqueeStorageData == null)
		{
			marqueeStorageData = AddOrUpdateMarqueeStorageData(data);
		}
		marqueeStorageData.ScrollingTime++;
		SaveMarqueeStorageDataMap();
	}

	public int GetScrollingTime(MarqueeData data)
	{
		return GetMarqueeStorageData(data)?.ScrollingTime ?? 0;
	}

	public MarqueeStorageData? GetMarqueeStorageData(MarqueeData data)
	{
		if (!data.IsClientMarquee)
		{
			if (!SeverMarqueeStorageDataMap.TryGetValue(data.Id, out MarqueeStorageData value))
			{
				return null;
			}
			return value;
		}
		if (!ClientMarqueeStorageDataMap.TryGetValue(data.Id, out MarqueeStorageData value2))
		{
			return null;
		}
		return value2;
	}

	private MarqueeStorageData AddOrUpdateMarqueeStorageData(MarqueeData data)
	{
		MarqueeStorageData marqueeStorageData = GetMarqueeStorageData(data);
		if (marqueeStorageData == null)
		{
			marqueeStorageData = new MarqueeStorageData(data.EndTime);
			if (data.IsClientMarquee)
			{
				ClientMarqueeStorageDataMap[data.Id] = marqueeStorageData;
			}
			else
			{
				SeverMarqueeStorageDataMap[data.Id] = marqueeStorageData;
			}
		}
		else
		{
			marqueeStorageData.EndTime = data.EndTime;
		}
		return marqueeStorageData;
	}

	private void SaveMarqueeStorageDataMap()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.MarqueeScrollingMap, SeverMarqueeStorageDataMap);
	}

	public MarqueeData? PeekMarqueeData()
	{
		if (MarqueeQueueInternal == null || MarqueeQueueInternal.Count <= 0)
		{
			return null;
		}
		return MarqueeQueueInternal[0];
	}

	public MarqueeData? GetNextMarquee()
	{
		if (MarqueeQueueInternal == null || MarqueeQueueInternal.Count <= 1)
		{
			return null;
		}
		return MarqueeQueueInternal[1];
	}

	public MarqueeData? RemoveMarqueeData(string? incId)
	{
		for (int i = 0; i < MarqueeQueueInternal.Count; i++)
		{
			MarqueeData marqueeData = MarqueeQueueInternal[i];
			if (marqueeData.Id == incId)
			{
				MarqueeQueueInternal.RemoveAt(i);
				return marqueeData;
			}
		}
		return null;
	}

	public void RemoveAllMarqueeData()
	{
		CurMarqueeInternal = null;
		MarqueeQueueInternal = new List<MarqueeData>();
	}

	public void RemoveServerMarqueeData()
	{
		CurMarqueeInternal = null;
		List<MarqueeData> list = new List<MarqueeData>();
		foreach (MarqueeData item in MarqueeQueueInternal)
		{
			if (item.IsClientMarquee)
			{
				list.Add(item);
			}
		}
		MarqueeQueueInternal = list;
	}

	public void SortMarqueeQueue()
	{
		MarqueeQueueInternal?.Sort((MarqueeData a, MarqueeData b) => a.BeginTime.CompareTo(b.BeginTime));
	}

	public double GetMarqueeDataLeftTime(MarqueeData data)
	{
		double num = data.EndTime - TimeUtil.Instance.GetServerTime();
		if (num <= 0.0)
		{
			num = 1.0;
		}
		return num;
	}

	public static MarqueeModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MarqueeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MarqueeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
