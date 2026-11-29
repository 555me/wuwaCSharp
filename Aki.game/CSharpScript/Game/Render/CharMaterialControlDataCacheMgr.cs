using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using UnrealEngine;

namespace CSharpScript.Game.Render;

public class CharMaterialControlDataCacheMgr : Singleton
{
	protected readonly Dictionary<string, CharMaterialControlDataCache> DataCacheMap = new Dictionary<string, CharMaterialControlDataCache>();

	protected readonly Dictionary<string, float> DataCacheGcCountDownTime = new Dictionary<string, float>();

	protected readonly List<string> WaitingRemoveDataCacheNames = new List<string>();

	private readonly Stat? TickStat;

	private float TickTime;

	private readonly float GcTimeInterval = 60000f;

	private readonly float GcTimeIntervalEditor;

	private readonly float TickTimeInterval = 10000f;

	private readonly float TickTimeIntervalEditor = 10f;

	private static CharMaterialControlDataCacheMgr? _instance;

	public static CharMaterialControlDataCacheMgr Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new CharMaterialControlDataCacheMgr();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public CharMaterialControlDataCacheMgr()
	{
		TickTime = (GlobalData.IsPlayInEditor ? TickTimeIntervalEditor : TickTimeInterval);
		TickStat = Stat.Create("CharMaterialControlDataCacheMgr.Tick", "", "");
	}

	protected override bool OnInit()
	{
		TickSystem.Instance.Add((Action<float>)Tick, "CharMaterialControlDataCacheMgr.Tick", (ETickingGroup)3, false, 0, false);
		return true;
	}

	public CharMaterialControlDataCache? GetOrCreateDataCache(PD_CharacterControllerData_C? data)
	{
		if (data == null)
		{
			return null;
		}
		string pathName = UKismetSystemLibrary.GetPathName((UObject)(object)data);
		if (!DataCacheMap.TryGetValue(pathName, out CharMaterialControlDataCache value))
		{
			value = new CharMaterialControlDataCache(pathName, data);
			DataCacheMap[pathName] = value;
		}
		value.RefCount++;
		if (DataCacheGcCountDownTime.ContainsKey(pathName))
		{
			DataCacheGcCountDownTime.Remove(pathName);
		}
		return value;
	}

	public void RecycleDataCache(string dataName)
	{
		if (!DataCacheMap.TryGetValue(dataName, out CharMaterialControlDataCache value))
		{
			Log.Instance.Error((ELogModule)77, (ELogAuthor)41, "RecycleDataCache: dataCache不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		value.RefCount--;
		if (value.RefCount <= 0)
		{
			float value2 = (GlobalData.IsPlayInEditor ? GcTimeIntervalEditor : GcTimeInterval);
			DataCacheGcCountDownTime[dataName] = value2;
			if (value.RefCount < 0)
			{
				Log.Instance.Error((ELogModule)77, (ELogAuthor)41, "RecycleDataCache: dataCache引用计数出错", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private void Tick(float deltaTime)
	{
		TickTime -= deltaTime;
		if (TickTime > 0f)
		{
			return;
		}
		float num = (GlobalData.IsPlayInEditor ? TickTimeIntervalEditor : TickTimeInterval);
		float num2 = num - TickTime;
		foreach (string item in new List<string>(DataCacheGcCountDownTime.Keys))
		{
			float num3 = DataCacheGcCountDownTime[item] - num2;
			if (num3 <= 0f)
			{
				WaitingRemoveDataCacheNames.Add(item);
			}
			else
			{
				DataCacheGcCountDownTime[item] = num3;
			}
		}
		if (WaitingRemoveDataCacheNames.Count > 0)
		{
			foreach (string waitingRemoveDataCacheName in WaitingRemoveDataCacheNames)
			{
				DataCacheGcCountDownTime.Remove(waitingRemoveDataCacheName);
				if (DataCacheMap.ContainsKey(waitingRemoveDataCacheName))
				{
					DataCacheMap.Remove(waitingRemoveDataCacheName);
				}
			}
			WaitingRemoveDataCacheNames.Clear();
		}
		TickTime = num;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		CharMaterialControlDataCacheMgr? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static CharMaterialControlDataCacheMgr()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
