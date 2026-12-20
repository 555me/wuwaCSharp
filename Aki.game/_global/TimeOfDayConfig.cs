using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

[Config(0)]
public class TimeOfDayConfig : ConfigBase
{
	private List<TTodTimeSpan> DayStateMinuteSpanList = new List<TTodTimeSpan>();

	private readonly List<FGameplayTag> BanGameplayTagList = new List<FGameplayTag>();

	private static TimeOfDayConfig? _Instance;

	public static TimeOfDayConfig Instance => _Instance;

	public Nullable GetConfig()
	{
		return ConfigTimeOfDayById.GetConfig(1, true);
	}

	public double GetInitTimeSecond()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig();
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			TimeOfDay valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.InitTime;
		}
		return num * 60;
	}

	public double GetMaxV()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig();
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			TimeOfDay valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.V;
		}
		return 60 * num;
	}

	public double GetA()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = GetConfig();
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			TimeOfDay valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.A;
		}
		return 60 * num;
	}

	public double GetRate()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!GetConfig().HasValue)
		{
			Log.Instance.Error((ELogModule)94, (ELogAuthor)16, "时间流速比未配置", default(ReadOnlySpan<(string, object)>));
			return 0.0;
		}
		TimeOfDay value = GetConfig().Value;
		return value.Rate;
	}

	public bool InitDayStateTimeSpanList()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (!GetConfig().HasValue)
		{
			return false;
		}
		Nullable config = GetConfig();
		if (config.HasValue)
		{
			TimeOfDay value = config.Value;
			if (value.StateSpanLength > 0)
			{
				DayStateMinuteSpanList.Clear();
				value = config.Value;
				int stateSpanLength = value.StateSpanLength;
				for (int i = 0; i < stateSpanLength; i++)
				{
					value = config.Value;
					Nullable val = value.StateSpan(i);
					DicIntInt value2 = val.Value;
					int key = value2.Key;
					value2 = val.Value;
					TTodTimeSpan item = new TTodTimeSpan(key, value2.Value);
					DayStateMinuteSpanList.Add(item);
				}
				DayStateMinuteSpanList.Sort((TTodTimeSpan a, TTodTimeSpan b) => (a.StartTime < b.StartTime) ? 1 : 0);
				return true;
			}
		}
		return false;
	}

	public ETodDayState GetDayStateByGameTimeMinute(double minute)
	{
		if (DayStateMinuteSpanList.Count == 0 && !InitDayStateTimeSpanList())
		{
			Log.Instance.Error((ELogModule)94, (ELogAuthor)16, "时间区间配置错误", default(ReadOnlySpan<(string, object)>));
			return ETodDayState.One;
		}
		ETodDayState eTodDayState = ETodDayState.One;
		foreach (TTodTimeSpan dayStateMinuteSpan in DayStateMinuteSpanList)
		{
			if (TodDayTime.CheckInMinuteSpan(minute, dayStateMinuteSpan))
			{
				eTodDayState = (ETodDayState)DayStateMinuteSpanList.IndexOf(dayStateMinuteSpan);
				break;
			}
		}
		if (eTodDayState >= ETodDayState.Count)
		{
			Log.Instance.Error((ELogModule)94, (ELogAuthor)16, "时间区间配置超出范围", default(ReadOnlySpan<(string, object)>));
			return ETodDayState.One;
		}
		return eTodDayState;
	}

	public List<FGameplayTag> GetBanGameplayTags()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (BanGameplayTagList.Count > 0)
		{
			return BanGameplayTagList;
		}
		Nullable config = GetConfig();
		if (!config.HasValue)
		{
			return BanGameplayTagList;
		}
		TimeOfDay value = config.Value;
		int banTagLength = value.BanTagLength;
		for (int i = 0; i < banTagLength; i++)
		{
			value = config.Value;
			Nullable gameplayTagByName = GameplayTagUtils.GetGameplayTagByName(value.BanTag(i));
			if (gameplayTagByName.HasValue)
			{
				BanGameplayTagList.Add(gameplayTagByName.Value);
			}
		}
		return BanGameplayTagList;
	}

	public IReadOnlyList<DaySelectPreset>? GetDayTimeChangePresets()
	{
		return ConfigDaySelectPresetAll.GetConfigList(true);
	}

	public Nullable GetDayTimeChangeConfig(int id)
	{
		return ConfigDaySelectPresetById.GetConfig(id, true) ?? ((Nullable)null);
	}

	public string GetTimeChangeText(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		DaySelectPreset value = GetDayTimeChangeConfig(id).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null) ?? "";
	}

	public static TimeOfDayConfig GetOrCreateInstance()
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
		_Instance = new TimeOfDayConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TimeOfDayConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
