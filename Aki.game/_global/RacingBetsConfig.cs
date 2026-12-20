using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class RacingBetsConfig : ConfigBase
{
	private readonly Dictionary<int, Dictionary<int, int>> SortIdToPointIdCache = new Dictionary<int, Dictionary<int, int>>();

	private int PointTotalNum;

	private static RacingBetsConfig? _Instance;

	public static RacingBetsConfig Instance => _Instance;

	public Nullable GetRacingBetsSeasonConfig(int seasonId)
	{
		Nullable config = ConfigRacingBetsSeasonById.GetConfig(seasonId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBetsSeason表无效id", new ReadOnlySpan<(string, object)>(("SeasonId", (object)seasonId)));
			return null;
		}
		return config;
	}

	public Nullable GetRacingBetsGroupMatch(int matchId)
	{
		Nullable config = ConfigRacingBetsGroupMatchById.GetConfig(matchId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBetsGroupMatch表无效MatchId", new ReadOnlySpan<(string, object)>(("MatchId", (object)matchId)));
			return null;
		}
		return config;
	}

	public Nullable GetRacingBetsLegMatches(int id)
	{
		Nullable config = ConfigRacingBetsLegMatchesById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBetsLegMatches表无效Id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<RacingBetsReward>? GetRacingBetsRewardList(int seasonId)
	{
		IReadOnlyList<RacingBetsReward> configList = ConfigRacingBetsRewardBySeasonId.GetConfigList(seasonId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBetsReward表无效seasonId", new ReadOnlySpan<(string, object)>(("seasonId", (object)seasonId)));
			return null;
		}
		return configList;
	}

	public Nullable GetRacingBetsReward(int id)
	{
		Nullable config = ConfigRacingBetsRewardById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBetsReward表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetRacingBetsBulletScreen(int bulletScreenId)
	{
		Nullable config = ConfigRacingBetsBulletScreenById.GetConfig(bulletScreenId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBetsBulletScreen表无效bulletScreenId", new ReadOnlySpan<(string, object)>(("bulletScreenId", (object)bulletScreenId)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<RacingBetsBulletScreen>? GetRacingBetsBulletScreenList(int seasonId)
	{
		IReadOnlyList<RacingBetsBulletScreen> configList = ConfigRacingBetsBulletScreenBySeasonId.GetConfigList(seasonId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBetsBulletScreen表无效seasonId", new ReadOnlySpan<(string, object)>(("seasonId", (object)seasonId)));
			return null;
		}
		return configList;
	}

	public IReadOnlyList<RacingBettingGear>? GetRacingBettingGearList(int seasonId)
	{
		IReadOnlyList<RacingBettingGear> configList = ConfigRacingBettingGearBySeasonId.GetConfigList(seasonId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBettingGear表无效seasonId", new ReadOnlySpan<(string, object)>(("seasonId", (object)seasonId)));
			return null;
		}
		return configList;
	}

	public IReadOnlyList<RacingBetConversionRate>? GetRacingBetConversionRateList(int seasonId)
	{
		IReadOnlyList<RacingBetConversionRate> configList = ConfigRacingBetConversionRateBySeasonId.GetConfigList(seasonId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBetConversionRate表无效seasonId", new ReadOnlySpan<(string, object)>(("seasonId", (object)seasonId)));
			return null;
		}
		return configList;
	}

	public Nullable GetRacingBetMapPointConfig(int pointId)
	{
		Nullable config = ConfigRacingBetMapPointById.GetConfig(pointId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)79, "RacingBetMapPoint表无效pointId", new ReadOnlySpan<(string, object)>(("pointId", (object)pointId)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<RacingBetMapPoint>? GetRacingBetMapPointList(int seasonId)
	{
		IReadOnlyList<RacingBetMapPoint> configList = ConfigRacingBetMapPointBySeasonId.GetConfigList(seasonId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBetMapPoint表无效seasonId", new ReadOnlySpan<(string, object)>(("seasonId", (object)seasonId)));
			return null;
		}
		return configList;
	}

	public Nullable GetRacingBetRankOpenTime(int legMatchId)
	{
		Nullable config = ConfigRacingBetRankOpenTimeById.GetConfig(legMatchId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "RacingBetRankOpenTime表无效legMatchId", new ReadOnlySpan<(string, object)>(("legMatchId", (object)legMatchId)));
			return null;
		}
		return config;
	}

	public Nullable GetRacingBetsDangoBroadcast(int dangoId)
	{
		Nullable config = ConfigDangoBroadcastById.GetConfig(dangoId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)59, "DangoBroadcast表无效dangoId", new ReadOnlySpan<(string, object)>(("dangoId", (object)dangoId)));
			return null;
		}
		return config;
	}

	public int GetRacingBetConversionRate(int rank)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRacingBetConversionRateById.GetConfig(rank, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)79, "RacingBetConversionRate表无效rank", new ReadOnlySpan<(string, object)>(("rank", (object)rank)));
			return 0;
		}
		RacingBetConversionRate value = config.Value;
		return value.ConversionRate;
	}

	public int? GetPointIdBySortId(int seasonId, int sortId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (!SortIdToPointIdCache.ContainsKey(seasonId))
		{
			IReadOnlyList<RacingBetMapPoint> racingBetMapPointList = GetRacingBetMapPointList(seasonId);
			if (racingBetMapPointList == null)
			{
				return null;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (RacingBetMapPoint item in racingBetMapPointList)
			{
				RacingBetMapPoint current = item;
				dictionary[current.SortId] = current.Id;
			}
			SortIdToPointIdCache[seasonId] = dictionary;
		}
		if (!SortIdToPointIdCache[seasonId].TryGetValue(sortId, out var value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("seasonId", seasonId);
			buffer[1] = ("sortId", sortId);
			instance.Error((ELogModule)242, (ELogAuthor)79, "GetPointIdBySortId pointId is undefined", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return value;
	}

	public int GetPointTotal(int seasonId)
	{
		if (PointTotalNum != 0)
		{
			return PointTotalNum;
		}
		IReadOnlyList<RacingBetMapPoint> racingBetMapPointList = GetRacingBetMapPointList(seasonId);
		if (racingBetMapPointList == null)
		{
			return 0;
		}
		PointTotalNum = racingBetMapPointList.Count;
		return PointTotalNum;
	}

	public IReadOnlyList<RacingBetsRuleTextPool>? GetRandomRuleTextPool(int seasonId)
	{
		return ConfigRacingBetsRuleTextPoolBySeasonId.GetConfigList(seasonId, true);
	}

	public string GetRandomRuleText(int seasonId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RacingBetsRuleTextPool> configList = ConfigRacingBetsRuleTextPoolBySeasonId.GetConfigList(seasonId, true);
		if (configList == null || configList.Count == 0)
		{
			return string.Empty;
		}
		int index = new Random().Next(configList.Count);
		RacingBetsRuleTextPool val = configList[index];
		return val.RuleText;
	}

	public float GetRuleRate()
	{
		return ConfigCommonParamById.GetFloatConfig("RacingBetsBroadcastRuleRate").GetValueOrDefault();
	}

	public IReadOnlyList<RacingBetsMatch>? GetMatchTableConfigBySeasonId(int seasonId)
	{
		return ConfigRacingBetsMatchBySeasonId.GetConfigList(seasonId, true);
	}

	public Nullable GetMatchTableConfigById(int id)
	{
		return ConfigRacingBetsMatchById.GetConfig(id, true);
	}

	public Dictionary<int, int>? GetLegMatchOrganMap(int seasonId, int legMatchId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Nullable racingBetsLegMatches = GetRacingBetsLegMatches(legMatchId);
		if (!racingBetsLegMatches.HasValue)
		{
			return null;
		}
		RacingBetsLegMatches value = racingBetsLegMatches.Value;
		int organListLength = value.OrganListLength;
		List<string> list = new List<string>(organListLength);
		for (int i = 0; i < organListLength; i++)
		{
			value = racingBetsLegMatches.Value;
			list.Add(value.OrganList(i));
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int pointTotal = GetPointTotal(seasonId);
		if (pointTotal == 0)
		{
			return dictionary;
		}
		foreach (string item in list)
		{
			string[] array = item.Split(':');
			if (array.Length >= 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2))
			{
				int sortId = ((result - 1) % pointTotal + pointTotal) % pointTotal + 1;
				int? pointIdBySortId = GetPointIdBySortId(seasonId, sortId);
				if (pointIdBySortId.HasValue)
				{
					dictionary[pointIdBySortId.Value] = result2;
				}
			}
		}
		return dictionary;
	}

	public Nullable GetOrganConfig(int organId)
	{
		Nullable config = ConfigRacingBetsOrganById.GetConfig(organId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)242, (ELogAuthor)79, "RacingBetsOrgan表无效organId", new ReadOnlySpan<(string, object)>(("organId", (object)organId)));
			return null;
		}
		return config;
	}

	public List<int> GetDangoIdByType(ERacingBetsDangoType type)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Dango> configList = ConfigDangoByType.GetConfigList((int)type, true);
		if (configList == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (Dango item in configList)
		{
			Dango current = item;
			list.Add(current.Id);
		}
		return list;
	}

	public static RacingBetsConfig GetOrCreateInstance()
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
		_Instance = new RacingBetsConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RacingBetsConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
