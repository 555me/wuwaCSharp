using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class WheelTowerConfig : ConfigBase
{
	private static WheelTowerConfig? _Instance;

	public static WheelTowerConfig Instance => _Instance;

	public Nullable GetTowerConfig(int cycleId)
	{
		return ConfigNewTowerParamByCycleId.GetConfig(cycleId, true);
	}

	public Nullable GetLevelConfigById(int levelId)
	{
		return ConfigNewTowerLevelById.GetConfig(levelId, true);
	}

	public IReadOnlyList<NewTowerLevel>? GetLevelConfigListByCycleId(int cycleId)
	{
		return ConfigNewTowerLevelByCycleId.GetConfigList(cycleId, true);
	}

	public Nullable GetWaveConfigById(int waveId)
	{
		return ConfigNewTowerWaveById.GetConfig(waveId, true);
	}

	public IReadOnlyList<NewTowerWave>? GetWaveConfigListByLevelId(int levelId)
	{
		return ConfigNewTowerWaveByLevel.GetConfigList(levelId, true);
	}

	public Nullable GetBossBuffConfigById(int buffId)
	{
		return ConfigNewTowerBossBuffById.GetConfig(buffId, true);
	}

	public Nullable GetBuffConfigById(int buffId)
	{
		return ConfigNewTowerBuffById.GetConfig(buffId, true);
	}

	public Nullable GetRewardConfigById(int rewardId)
	{
		return ConfigNewTowerScoreRewardById.GetConfig(rewardId, true);
	}

	public IReadOnlyList<NewTowerScoreReward>? GetRewardConfigListByLevelId(int levelId)
	{
		return ConfigNewTowerScoreRewardByLevelId.GetConfigList(levelId, true);
	}

	public IReadOnlyList<NewTowerRole>? GetRoleConfigList()
	{
		return ConfigNewTowerRoleAll.GetConfigList(true);
	}

	public Nullable GetRoleConfigByRoleId(int roleId)
	{
		return ConfigNewTowerRoleById.GetConfig(roleId, true);
	}

	public Nullable GetTagConfigByTagId(int tagId)
	{
		return ConfigNewTowerTagById.GetConfig(tagId, true);
	}

	public Nullable GetBossBuffConfig(int id)
	{
		return ConfigNewTowerBossBuffById.GetConfig(id, true);
	}

	public Nullable GetSeasonConfig(int seasonId)
	{
		return ConfigNewTowerSeasonById.GetConfig(seasonId, true);
	}

	public int GetSeasonScoreItemId(int seasonId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable seasonConfig = GetSeasonConfig(seasonId);
		if (!seasonConfig.HasValue)
		{
			return 0;
		}
		NewTowerSeason valueOrDefault = seasonConfig.GetValueOrDefault();
		return valueOrDefault.ScoreItem;
	}

	public IReadOnlyList<NewTowerSeason>? GetAllSeasonConfigs()
	{
		return ConfigNewTowerSeasonAll.GetConfigList(true);
	}

	public Nullable GetSeasonTaskRewardConfig(int taskId)
	{
		return ConfigNewTowerSeasonAwardById.GetConfig(taskId, true);
	}

	public Nullable GetSeasonScoreRewardConfig(int rewardId)
	{
		return ConfigNewTowerSeasonSAwardById.GetConfig(rewardId, true);
	}

	public IReadOnlyList<NewTowerSeasonSAward>? GetSeasonScoreRewardConfigList(int seasonId)
	{
		return ConfigNewTowerSeasonSAwardBySeasonId.GetConfigList(seasonId, true);
	}

	public Nullable GetTeamFeatureConfig(int id)
	{
		return ConfigNewTowerTeamFeatureById.GetConfig(id, true);
	}

	public Nullable GetScoreLevelConfigByLevel(string level)
	{
		return ConfigNewTowerScoreLevelByLevel.GetConfig(level, true);
	}

	public Nullable GetScoreLevelConfigById(int id)
	{
		return ConfigNewTowerScoreLevelById.GetConfig(id, true);
	}

	public Nullable GetMedalConfigById(int id)
	{
		return ConfigNewTowerMedalById.GetConfig(id, true);
	}

	public IReadOnlyList<NewTowerMedal>? GetMedalConfigListByGroupId(int groupId)
	{
		return ConfigNewTowerMedalByGroupId.GetConfigList(groupId, true);
	}

	public IReadOnlyList<NewTowerMedal>? GetMedalConfigListBySeasonId(int seasonId)
	{
		return ConfigNewTowerMedalBySeasonId.GetConfigList(seasonId, true);
	}

	public static WheelTowerConfig GetOrCreateInstance()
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
		_Instance = new WheelTowerConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WheelTowerConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
