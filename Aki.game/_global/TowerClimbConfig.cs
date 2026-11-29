using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class TowerClimbConfig : ConfigBase
{
	private static TowerClimbConfig? _Instance;

	public static TowerClimbConfig Instance => _Instance;

	public int GetAreaFloorNumber(int season, int difficulty, int area)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TowerConfig> configList = ConfigTowerConfigBySeason.GetConfigList((difficulty == 3) ? season : 0, true);
		int num = 0;
		if (configList != null)
		{
			foreach (TowerConfig item in configList)
			{
				TowerConfig current = item;
				if (current.Difficulty == difficulty && current.AreaNum == area)
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetDifficultyFloorNumber(int season, int difficulty)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TowerConfig> configList = ConfigTowerConfigBySeason.GetConfigList((difficulty == 3) ? season : 0, true);
		int num = 0;
		if (configList != null)
		{
			foreach (TowerConfig item in configList)
			{
				TowerConfig current = item;
				if (current.Difficulty == difficulty)
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetDifficultyLastFloor(int season, int difficulty)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TowerConfig> configList = ConfigTowerConfigBySeason.GetConfigList((difficulty == 3) ? season : 0, true);
		int num = -1;
		int num2 = -1;
		int result = -1;
		if (configList != null)
		{
			foreach (TowerConfig item in configList)
			{
				TowerConfig current = item;
				if (current.Difficulty == difficulty)
				{
					if (num < current.AreaNum)
					{
						num = current.AreaNum;
						num2 = -1;
					}
					if (num2 < current.Floor)
					{
						result = current.Id;
					}
				}
			}
		}
		return result;
	}

	public int[] GetDifficultyAllFloor(int season, int difficulty)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TowerConfig> configList = ConfigTowerConfigBySeason.GetConfigList((difficulty == 3) ? season : 0, true);
		List<int> list = new List<int>();
		if (configList != null)
		{
			foreach (TowerConfig item in configList)
			{
				TowerConfig current = item;
				if (current.Difficulty == difficulty)
				{
					list.Add(current.Id);
				}
			}
		}
		return list.ToArray();
	}

	public int[] GetDifficultyAllAreaFirstFloor(int season, int difficulty)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TowerConfig> configList = ConfigTowerConfigBySeason.GetConfigList((difficulty == 3) ? season : 0, true);
		int num = -1;
		List<int> list = new List<int>();
		if (configList != null)
		{
			foreach (TowerConfig item in configList)
			{
				TowerConfig current = item;
				if (current.Difficulty == difficulty && num != current.AreaNum)
				{
					list.Add(current.Id);
					num = current.AreaNum;
				}
			}
		}
		return list.ToArray();
	}

	public int[] GetDifficultyAreaAllFloor(int season, int difficulty, int area)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TowerConfig> configList = ConfigTowerConfigBySeason.GetConfigList((difficulty == 3) ? season : 0, true);
		List<int> list = new List<int>();
		if (configList != null)
		{
			foreach (TowerConfig item in configList)
			{
				TowerConfig current = item;
				if (difficulty == current.Difficulty && area == current.AreaNum)
				{
					list.Add(current.Id);
				}
			}
		}
		return list.ToArray();
	}

	public IReadOnlyList<IntPair>? GetDifficultyReward(int difficulty, int rewardGroup)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (rewardGroup == 0)
		{
			return null;
		}
		IReadOnlyList<TowerSeasonReward> configList = ConfigTowerSeasonRewardByDifficulty.GetConfigList(difficulty, true);
		if (configList == null)
		{
			return null;
		}
		foreach (TowerSeasonReward item in configList)
		{
			TowerSeasonReward current = item;
			if (current.RewardGroup == rewardGroup)
			{
				return current.Reward();
			}
		}
		return null;
	}

	public string GetTowerBuffDesc(long buffId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		TowerBuff value = GetTowerBuffConfig(buffId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Desc, (string)null);
	}

	public string GetTowerBuffName(long buffId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		TowerBuff value = GetTowerBuffConfig(buffId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
	}

	public string? GetTowerBuffIcon(long buffId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerBuffConfig = GetTowerBuffConfig(buffId);
		if (!towerBuffConfig.HasValue)
		{
			return null;
		}
		TowerBuff valueOrDefault = towerBuffConfig.GetValueOrDefault();
		return valueOrDefault.Icon;
	}

	public Nullable GetTowerBuffConfig(long buffId)
	{
		return ConfigTowerBuffById.GetConfig(buffId, true) ?? ((Nullable)null);
	}

	public IReadOnlyList<int>? GetFloorTarget(int floorId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerConfigById.GetConfig(floorId, true);
		if (!config.HasValue)
		{
			return null;
		}
		TowerConfig valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.TargetConfig();
	}

	public Nullable GetTargetConfig(int targetId)
	{
		return ConfigTowerTargetById.GetConfig(targetId, true);
	}

	public int GetNextFloorInArea(int towerId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerConfigById.GetConfig(towerId, true);
		TowerConfig value = config.Value;
		IReadOnlyList<TowerConfig> configList = ConfigTowerConfigBySeason.GetConfigList(value.Season, true);
		if (configList != null)
		{
			foreach (TowerConfig item in configList)
			{
				TowerConfig current = item;
				int difficulty = current.Difficulty;
				value = config.Value;
				if (difficulty != value.Difficulty)
				{
					continue;
				}
				int areaNum = current.AreaNum;
				value = config.Value;
				if (areaNum == value.AreaNum)
				{
					int floor = current.Floor;
					value = config.Value;
					if (floor > value.Floor)
					{
						return current.Id;
					}
				}
			}
		}
		return 0;
	}

	public int GetLastFloorInArea(int towerId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerConfigById.GetConfig(towerId, true);
		TowerConfig value = config.Value;
		if (value.Floor == 1)
		{
			return 0;
		}
		value = config.Value;
		IReadOnlyList<TowerConfig> configList = ConfigTowerConfigBySeason.GetConfigList(value.Season, true);
		int result = 0;
		if (configList != null)
		{
			foreach (TowerConfig item in configList)
			{
				TowerConfig current = item;
				int difficulty = current.Difficulty;
				value = config.Value;
				if (difficulty != value.Difficulty)
				{
					continue;
				}
				int areaNum = current.AreaNum;
				value = config.Value;
				if (areaNum == value.AreaNum)
				{
					int floor = current.Floor;
					value = config.Value;
					if (floor < value.Floor)
					{
						result = current.Id;
					}
				}
			}
		}
		return result;
	}

	public Nullable GetTowerInfo(int towerId)
	{
		return ConfigTowerConfigById.GetConfig(towerId, true);
	}

	public Nullable GetTowerSeason(int seasonId)
	{
		return ConfigTowerSeasonById.GetConfig(seasonId, true);
	}

	public string GetTowerAreaName(int towerId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		TowerConfig value = ConfigTowerConfigById.GetConfig(towerId, true).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.AreaName, (string)null);
	}

	public string GetNewTowerDifficultTitle(int difficultId)
	{
		return difficultId switch
		{
			1 => ConfigMultiTextLang.GetLocalTextNew("NewTower_Diffcult_1", (string)null) ?? string.Empty, 
			2 => ConfigMultiTextLang.GetLocalTextNew("NewTower_Diffcult_2", (string)null) ?? string.Empty, 
			3 => ConfigMultiTextLang.GetLocalTextNew("NewTower_Diffcult_3", (string)null) ?? string.Empty, 
			4 => ConfigMultiTextLang.GetLocalTextNew("NewTower_Diffcult_4", (string)null) ?? string.Empty, 
			_ => ConfigMultiTextLang.GetLocalTextNew("NewTower_Diffcult_1", (string)null) ?? string.Empty, 
		};
	}

	public static TowerClimbConfig GetOrCreateInstance()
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
		_Instance = new TowerClimbConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TowerClimbConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
