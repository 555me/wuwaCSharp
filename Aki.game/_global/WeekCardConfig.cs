using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class WeekCardConfig : ConfigBase
{
	private static WeekCardConfig? _Instance;

	public static WeekCardConfig Instance => _Instance;

	public Nullable GetConfig(int key)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigWeekCardById.GetConfig(key, true);
		if (!config.HasValue)
		{
			return null;
		}
		return config.Value;
	}

	public Nullable GetWeekConfigByPayGiftId(int giftId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigWeekCardByPayGiftId.GetConfig(giftId, true);
		if (!config.HasValue)
		{
			return null;
		}
		return config.Value;
	}

	public Nullable GetContentConfig(int contentId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigWeekCardContentById.GetConfig(contentId, true);
		if (!config.HasValue)
		{
			return null;
		}
		return config.Value;
	}

	public List<WeekCard> GetConfigListByKind(EWeekCardKind kind)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		EWeekCardShowType eWeekCardShowType = ((kind != EWeekCardKind.NewPlayer) ? EWeekCardShowType.Recommend : EWeekCardShowType.NewPlayer);
		IReadOnlyList<WeekCard> configList = ConfigWeekCardAll.GetConfigList(true);
		if (configList == null)
		{
			return new List<WeekCard>();
		}
		List<WeekCard> list = new List<WeekCard>();
		foreach (WeekCard item in configList)
		{
			WeekCard current = item;
			if (current.ShowType == (int)eWeekCardShowType)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public static WeekCardConfig GetOrCreateInstance()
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
		_Instance = new WeekCardConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeekCardConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
