using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Area;

namespace Aki.Game.Module.AberrantWeather;

[Config(0)]
public class AberrantWeatherConfig : ConfigBase
{
	private static AberrantWeatherConfig? _Instance;

	public static AberrantWeatherConfig Instance => _Instance;

	public IReadOnlyList<int> GetSeasonAreaIds()
	{
		return ConfigCommonParamById.GetIntArrayConfig("SeasonAreaIds") ?? Array.Empty<int>();
	}

	public bool IsSeasonSupportedInArea(int areaId)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<int> seasonAreaIds = GetSeasonAreaIds();
		if (areaId <= 0 || seasonAreaIds.Count == 0)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		while (areaId > 0 && hashSet.Add(areaId))
		{
			Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
			if (!areaInfo.HasValue)
			{
				return false;
			}
			foreach (int item in seasonAreaIds)
			{
				if (item > 0 && areaId == item)
				{
					return true;
				}
			}
			Area value = areaInfo.Value;
			areaId = value.Father;
		}
		return false;
	}

	public bool IsWorldPositionInAberrantWeatherRange(double worldX, double worldY)
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("AberrantWeatherWorldMapRanges");
		if (intArrayConfig == null)
		{
			return false;
		}
		for (int i = 0; i + 3 < intArrayConfig.Count; i += 4)
		{
			if (worldX >= (double)intArrayConfig[i] && worldX <= (double)intArrayConfig[i + 2] && worldY >= (double)intArrayConfig[i + 1] && worldY <= (double)intArrayConfig[i + 3])
			{
				return true;
			}
		}
		return false;
	}

	public Nullable GetSeasonConfig(int seasonId)
	{
		return ConfigSeasonWeatherById.GetConfig(seasonId, true);
	}

	public IReadOnlyList<SeasonWeather>? GetSeasonConfigAll()
	{
		return ConfigSeasonWeatherAll.GetConfigList(true);
	}

	public IReadOnlyDictionary<int, int> GetNextSeasonWeights(int seasonId)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Nullable seasonConfig = GetSeasonConfig(seasonId);
		if (!seasonConfig.HasValue)
		{
			return dictionary;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			SeasonWeather value = seasonConfig.Value;
			if (num2 >= value.NextSeasonWeightsLength)
			{
				break;
			}
			value = seasonConfig.Value;
			Nullable val = value.NextSeasonWeights(num);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				int key = value2.Key;
				value2 = val.Value;
				dictionary[key] = value2.Value;
			}
			num++;
		}
		return dictionary;
	}

	public string? GetTransitionCurvePath(int fromSeasonId, int toSeasonId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Nullable seasonConfig = GetSeasonConfig(fromSeasonId);
		if (!seasonConfig.HasValue)
		{
			return null;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			SeasonWeather value = seasonConfig.Value;
			if (num2 >= value.TransitionCurvesLength)
			{
				break;
			}
			value = seasonConfig.Value;
			Nullable val = value.TransitionCurves(num);
			if (val.HasValue)
			{
				DicIntString value2 = val.Value;
				if (value2.Key == toSeasonId)
				{
					value2 = val.Value;
					return value2.Value;
				}
			}
			num++;
		}
		return null;
	}

	public static AberrantWeatherConfig GetOrCreateInstance()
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
		_Instance = new AberrantWeatherConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AberrantWeatherConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
