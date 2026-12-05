using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;

public class SolarSpeedConfigContext : ActivityBaseData
{
	private readonly SolarSpeedModel AttachedModel;

	private Dictionary<int, TeamParKOurCfg>? CurrentCfgCacheInternal;

	private Dictionary<int, TeamParKOurReward>? CurrentRewardCacheInternal;

	private Dictionary<int, int>? InstanceId2LevelIdReverseCacheInternal;

	private List<SettleFlag>? SortedSettleCfgCacheInternal;

	public Dictionary<int, TeamParKOurCfg> CurrentCfgCache
	{
		get
		{
			if (CurrentCfgCacheInternal == null)
			{
				InitCurrentCfgCache();
			}
			return CurrentCfgCacheInternal;
		}
	}

	public Dictionary<int, TeamParKOurReward> CurrentRewardCache
	{
		get
		{
			if (CurrentRewardCacheInternal == null)
			{
				InitCurrentRewardCache();
			}
			return CurrentRewardCacheInternal;
		}
	}

	public List<SettleFlag> SortedSettleCfgCache
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if (SortedSettleCfgCacheInternal == null)
			{
				SortedSettleCfgCacheInternal = new List<SettleFlag>();
				IReadOnlyList<SettleFlag> configList = ConfigSettleFlagAll.GetConfigList(true);
				if (configList != null)
				{
					foreach (SettleFlag item in configList)
					{
						SortedSettleCfgCacheInternal.Add(item);
					}
					SortedSettleCfgCacheInternal.Sort((SettleFlag a, SettleFlag b) => a.Priority - b.Priority);
				}
			}
			return SortedSettleCfgCacheInternal;
		}
	}

	private Dictionary<int, int> InstanceId2LevelIdReverseMap
	{
		get
		{
			if (InstanceId2LevelIdReverseCacheInternal == null)
			{
				InitCurrentCfgCache();
			}
			return InstanceId2LevelIdReverseCacheInternal;
		}
	}

	private void InitCurrentCfgCache()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		CurrentCfgCacheInternal = new Dictionary<int, TeamParKOurCfg>();
		InstanceId2LevelIdReverseCacheInternal = new Dictionary<int, int>();
		foreach (TeamParKOurCfg config in ConfigTeamParKOurCfgAll.GetConfigList(true))
		{
			TeamParKOurCfg current = config;
			if (current.ActivityId == AttachedModel.CurrentActivityId)
			{
				CurrentCfgCacheInternal[current.Id] = current;
				InstanceId2LevelIdReverseCacheInternal[current.InstId] = current.Id;
			}
		}
	}

	private void InitCurrentRewardCache()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		CurrentRewardCacheInternal = new Dictionary<int, TeamParKOurReward>();
		foreach (TeamParKOurReward config in ConfigTeamParKOurRewardAll.GetConfigList(true))
		{
			TeamParKOurReward current = config;
			if (current.ActivityId == AttachedModel.CurrentActivityId)
			{
				CurrentRewardCacheInternal[current.Id] = current;
			}
		}
	}

	public SolarSpeedConfigContext(SolarSpeedModel model)
	{
		AttachedModel = model;
	}

	public void Dispose()
	{
		CurrentCfgCache.Clear();
		CurrentRewardCache.Clear();
	}

	public string? GetInfoPicturePathById(int id)
	{
		if (!CurrentCfgCache.TryGetValue(id, out var value))
		{
			return null;
		}
		return value.DescPicPath;
	}

	public int? GetLevelIdByInstanceId(int instanceId)
	{
		if (!InstanceId2LevelIdReverseMap.TryGetValue(instanceId, out var value))
		{
			return null;
		}
		return value;
	}

	public string? GetInfoPicturePathByInstanceId(int instanceId)
	{
		int? levelIdByInstanceId = GetLevelIdByInstanceId(instanceId);
		if (!levelIdByInstanceId.HasValue)
		{
			return null;
		}
		return GetInfoPicturePathById(levelIdByInstanceId.Value);
	}

	public string? GetTitleTextIdById(int id)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentCfgCache.TryGetValue(id, out var value))
		{
			return null;
		}
		Nullable config = ConfigInstanceDungeonById.GetConfig(value.InstId, true);
		if (!config.HasValue)
		{
			return null;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.MapName;
	}

	public string? GetRomePathById(int id)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentCfgCache.TryGetValue(id, out var value))
		{
			return null;
		}
		int instId = value.InstId;
		Nullable config = ConfigInstanceDungeonById.GetConfig(instId, true);
		if (!config.HasValue)
		{
			return null;
		}
		InstanceDungeon valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.DifficultyIcon;
	}

	public IReadOnlyList<int> GetTaskListById(int id)
	{
		if (id == 99)
		{
			return SolarSpeedDefine.bonusRewardList;
		}
		if (!CurrentCfgCache.TryGetValue(id, out var value) || value.GetTaskListArray() == null)
		{
			return new List<int>();
		}
		return value.GetTaskListArray();
	}

	public int GetRewardThresholdById(int id)
	{
		if (!CurrentRewardCache.TryGetValue(id, out var value))
		{
			return 0;
		}
		return value.RewardThreshold;
	}

	public List<TItem> GetRewardItemDataListById(int id)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> result = new List<TItem>();
		Nullable config = ConfigTeamParKOurRewardById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return result;
		}
		TeamParKOurReward value = config.Value;
		if (value.Reward == 0)
		{
			return result;
		}
		RewardConfig instance = RewardConfig.Instance;
		value = config.Value;
		return instance.GetDropPackagePreviewItemList(value.Reward);
	}

	public string? GetRewardTitleTextId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTeamParKOurRewardById.GetConfig(id, true);
		if (!config.HasValue)
		{
			return null;
		}
		TeamParKOurReward valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.TaskTitle;
	}
}
