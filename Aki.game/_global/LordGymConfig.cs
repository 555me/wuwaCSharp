using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class LordGymConfig : ConfigBase
{
	private static LordGymConfig? _Instance;

	public static LordGymConfig Instance => _Instance;

	public Nullable GetLordGymConfig(int lordId)
	{
		return ConfigLordGymById.GetConfig(lordId, true);
	}

	public IReadOnlyList<LordGym>? GetLordGymAllConfig()
	{
		return ConfigLordGymAll.GetConfigList(true);
	}

	public IReadOnlyList<LordGym>? GetLordGymAllConfigByDifficulty(int difficulty)
	{
		return ConfigLordGymByDifficulty.GetConfigList(difficulty, true);
	}

	public IReadOnlyList<LordGymEntrance>? GetLordGymEntranceAllConfig()
	{
		return ConfigLordGymEntranceAll.GetConfigList(true);
	}

	public Nullable GetLordGymEntranceConfig(int lordEntranceId)
	{
		return ConfigLordGymEntranceById.GetConfig(lordEntranceId, true);
	}

	public int[]? GetLordGymEntranceLordList(int lordEntranceId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigLordGymEntranceById.GetConfig(lordEntranceId, true);
		if (config.HasValue)
		{
			LordGymEntrance value = config.Value;
			return value.LordGymList();
		}
		return null;
	}

	public string? GetLordGymEntranceName(int lordEntranceId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigLordGymEntranceById.GetConfig(lordEntranceId, true);
		if (config.HasValue)
		{
			LordGymEntrance value = config.Value;
			return value.EntranceTitle;
		}
		return null;
	}

	public List<LordGymFilterType>? GetAllLordGymFilterTypeConfig()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		List<LordGymFilterType> list = ConfigCommon.ToList<LordGymFilterType>(ConfigLordGymFilterTypeAll.GetConfigList(true));
		if (list != null)
		{
			List<LordGymFilterType> list2 = new List<LordGymFilterType>();
			for (int i = 0; i < list.Count; i++)
			{
				LordGymFilterType val = list[i];
				if (val.IsEnable)
				{
					list2.Add(list[i]);
				}
			}
			list2.Sort((LordGymFilterType a, LordGymFilterType b) => a.Id - b.Id);
			return list2;
		}
		return list;
	}

	public static LordGymConfig GetOrCreateInstance()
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
		_Instance = new LordGymConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static LordGymConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
