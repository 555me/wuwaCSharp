using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ExploreLevelConfig : ConfigBase
{
	private static ExploreLevelConfig? _Instance;

	public static ExploreLevelConfig Instance => _Instance;

	public IReadOnlyList<ExploreReward>? GetExploreRewardListByCountry(int countryId)
	{
		return ConfigExploreRewardByCountry.GetConfigList(countryId, true);
	}

	public IReadOnlyList<ExploreScore>? GetExploreScoreConfigList()
	{
		return ConfigExploreScoreAll.GetConfigList(true);
	}

	public Dictionary<int, int>? GetDropShowInfo(int dropId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigDropPackageById.GetConfig(dropId, true);
		if (!config.HasValue)
		{
			return null;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			DropPackage value = config.Value;
			if (num2 >= value.DropPreviewLength)
			{
				break;
			}
			value = config.Value;
			Nullable val = value.DropPreview(num);
			DicIntInt value2 = val.Value;
			int key = value2.Key;
			value2 = val.Value;
			dictionary[key] = value2.Value;
			num++;
		}
		return dictionary;
	}

	public static ExploreLevelConfig GetOrCreateInstance()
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
		_Instance = new ExploreLevelConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExploreLevelConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
