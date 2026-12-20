using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Launcher.NetworkDetection;

[Config(0)]
public class ActivityRegressConfig : ConfigBase
{
	private static ActivityRegressConfig? _Instance;

	public static ActivityRegressConfig Instance => _Instance;

	public IReadOnlyList<RegressSignReward>? GetRegressSignRewards(int activityId, ERegressGrade grade)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RegressSignReward> configList = ConfigRegressSignRewardByGradeAndActivityId.GetConfigList((int)grade, activityId, true);
		if (configList == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("activityId:", activityId);
			buffer[1] = ("grade:", grade);
			instance.Error((ELogModule)245, (ELogAuthor)64, "回归活动->获取回流签到奖励配置失败,请检查配置表RegressSignReward", (ReadOnlySpan<(string, object)>)buffer);
		}
		List<RegressSignReward> list = new List<RegressSignReward>();
		IReadOnlyList<RegressSignReward> readOnlyList = configList;
		foreach (RegressSignReward item in readOnlyList ?? Array.Empty<RegressSignReward>())
		{
			RegressSignReward current = item;
			if (current.Version > 0)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public Nullable GetRegressQuestionnaireConfig(ERegressQuestionnaireType type)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		bool flag = LauncherNetworkDetectionController.Instance.IsGlobalPlayer();
		Nullable config = ConfigRegressInvestigationByInvestigationTypeAndIfGlobal.GetConfig((int)type, flag, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("type:", type);
			buffer[1] = ("ifGlobal:", flag);
			instance.Error((ELogModule)245, (ELogAuthor)64, "回归活动->获取回流调查问卷配置失败,请检查配置表RegressInvestigation", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return config.Value;
	}

	public IReadOnlyList<RegressBase>? GetRegressBaseConfigListByType(EActivityRegressEntranceType entryType)
	{
		if (entryType == EActivityRegressEntranceType.NewRole2)
		{
			Log.Instance.Error((ELogModule)245, (ELogAuthor)64, "[回流活动]ActivityRecallConfig.GetRecallBaseConfigByType->", new ReadOnlySpan<(string, object)>(("获取回流基础配置失败,请检查传入参数,请传入新角色1类型来获取配置，EntryType:", (object)entryType)));
			return null;
		}
		IReadOnlyList<RegressBase> configList = ConfigRegressBaseByEntryType.GetConfigList((int)entryType, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)245, (ELogAuthor)64, "[回流活动]ActivityRecallConfig.GetRecallBaseConfigByType->", new ReadOnlySpan<(string, object)>(("获取回流基础配置失败,请检查配置表RegressBase: entryType:", (object)entryType)));
		}
		return configList;
	}

	public Nullable GetRewardConfig(int rewardGroupId)
	{
		Nullable config = ConfigRewardConfigById.GetConfig(rewardGroupId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)245, (ELogAuthor)64, "[回流活动]ActivityRecallConfig.GetRewardConfig->", new ReadOnlySpan<(string, object)>(("获取回归奖励配置失败,请检查配置表奖励档次|RewardConfig: rewardGroupId:", (object)rewardGroupId)));
			return null;
		}
		return config;
	}

	public Nullable GetRegressQuestConfig(int taskId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRegressQuestById.GetConfig(taskId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<RegressBonusReward>? GetRegressBonusRewardConfigList(ERegressGrade grade)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RegressBonusReward> configList = ConfigRegressBonusRewardByGrade.GetConfigList((int)grade, true);
		List<RegressBonusReward> list = new List<RegressBonusReward>();
		IReadOnlyList<RegressBonusReward> readOnlyList = configList;
		foreach (RegressBonusReward item in readOnlyList ?? Array.Empty<RegressBonusReward>())
		{
			RegressBonusReward current = item;
			if (current.Version > 0)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public (Nullable, Nullable) GetRegressRoleEntryConfigTuple()
	{
		List<Nullable> sortedOpenRegressEntryConfigList = GetSortedOpenRegressEntryConfigList();
		return (sortedOpenRegressEntryConfigList[0], sortedOpenRegressEntryConfigList[1]);
	}

	public List<Nullable> GetSortedOpenRegressEntryConfigList()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		List<RegressEntry> regressEntryConfigByType = GetRegressEntryConfigByType(EActivityRegressEntranceType.NewRole1);
		if (regressEntryConfigByType == null)
		{
			return new List<Nullable>();
		}
		List<Nullable> list = new List<Nullable>();
		foreach (RegressEntry item3 in regressEntryConfigByType)
		{
			list.Add(item3);
		}
		list.Sort((Nullable config1, Nullable config2) =>
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			if (!config1.HasValue || !config2.HasValue)
			{
				int hasValue = (config1.HasValue ? 1 : 0);
				return (config2.HasValue ? 1 : 0) - hasValue;
			}
			int item = (ActivityRegressModel.Instance.CheckIfEntryOpen(config1.Value).Item1 ? 1 : 0);
			int item2 = (ActivityRegressModel.Instance.CheckIfEntryOpen(config2.Value).Item1 ? 1 : 0);
			if (item2 == item)
			{
				RegressEntry value = config1.Value;
				int id = value.Id;
				value = config2.Value;
				return id - value.Id;
			}
			return item2 - item;
		});
		return list;
	}

	public List<Nullable> GetSortedOpenRegressBaseConfigList()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RegressBase> lastestRegressBaseConfigList = ActivityRegressModel.Instance.GetLastestRegressBaseConfigList(EActivityRegressEntranceType.NewRole1);
		if (lastestRegressBaseConfigList == null)
		{
			return new List<Nullable>();
		}
		List<Nullable> list = new List<Nullable>();
		foreach (RegressBase item in lastestRegressBaseConfigList)
		{
			if (ActivityRegressModel.Instance.CheckIfEntryOpen(item).Item1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public Nullable GetRegressEntrySingleConfigByType(EActivityRegressEntranceType entryType)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<RegressEntry> regressEntryConfigByType = GetRegressEntryConfigByType(entryType);
		if (regressEntryConfigByType == null || regressEntryConfigByType.Count == 0)
		{
			return null;
		}
		return regressEntryConfigByType[0];
	}

	public List<RegressEntry> GetRegressEntryConfigByType(EActivityRegressEntranceType entryType)
	{
		if (entryType == EActivityRegressEntranceType.NewRole2)
		{
			Log.Instance.Error((ELogModule)245, (ELogAuthor)64, "[回流活动]ActivityRecallConfig.GetRegressEntryConfigByType->", new ReadOnlySpan<(string, object)>(("获取回流配置失败,请检查传入参数,请传入新角色1类型来获取配置,RegressEntry:entryType:", (object)entryType)));
			return new List<RegressEntry>();
		}
		IReadOnlyList<RegressEntry> configList = ConfigRegressEntryByEntryType.GetConfigList((int)entryType, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)245, (ELogAuthor)64, "[回流活动]ActivityRecallConfig.GetRegressEntryConfigByType->", new ReadOnlySpan<(string, object)>(("获取回流配置失败,请检查配置表RegressEntry: entryType:", (object)entryType)));
			return new List<RegressEntry>();
		}
		return new List<RegressEntry>(configList);
	}

	public List<RegressEntry> GetUnlockRegressEntryViewConfigList()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		List<RegressEntry> list = new List<RegressEntry>();
		Nullable regressEntrySingleConfigByType = GetRegressEntrySingleConfigByType(EActivityRegressEntranceType.NewMainLine);
		if (regressEntrySingleConfigByType.HasValue)
		{
			list.Add(regressEntrySingleConfigByType.Value);
		}
		Nullable regressEntrySingleConfigByType2 = GetRegressEntrySingleConfigByType(EActivityRegressEntranceType.NewArea);
		if (regressEntrySingleConfigByType2.HasValue)
		{
			list.Add(regressEntrySingleConfigByType2.Value);
		}
		(Nullable, Nullable) regressRoleEntryConfigTuple = GetRegressRoleEntryConfigTuple();
		Nullable item = regressRoleEntryConfigTuple.Item1;
		Nullable item2 = regressRoleEntryConfigTuple.Item2;
		bool flag = false;
		if (item.HasValue)
		{
			flag = ActivityRegressModel.Instance.CheckIfEntryOpen(item.Value).Item1;
		}
		bool flag2 = false;
		if (item2.HasValue)
		{
			flag2 = ActivityRegressModel.Instance.CheckIfEntryOpen(item2.Value).Item1;
		}
		if (flag | flag2)
		{
			if (flag && item.HasValue)
			{
				list.Add(item.Value);
			}
			if ((!flag & flag2) && item2.HasValue)
			{
				list.Add(item2.Value);
			}
		}
		return list;
	}

	public Nullable GetDoubleDropConfig(ERegressGrade grade)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRegressDoubleDropByGrade.GetConfig((int)grade, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public Nullable GetConditionGroup(int conditionId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigConditionGroupById.GetConfig(conditionId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public Nullable GetRegressRecommend(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRegressRecommendById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<RegressRecommend>? GetAllRegressRecommend()
	{
		return ConfigRegressRecommendAll.GetConfigList(true);
	}

	public IReadOnlyList<RegressRecommend>? GetRegressRecommendByType(ERegressRecommendType type)
	{
		return ConfigRegressRecommendByType.GetConfigList((int)type, true);
	}

	public IReadOnlyList<RegressRecommend>? GetRegressRecommendByGroup(int groupId)
	{
		return ConfigRegressRecommendByActivityGroup.GetConfigList(groupId, true);
	}

	public Nullable GetRegressDisposableReward(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRegressDisposableRewardById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public Nullable GetGachaRoleDevelopIns(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGachaRoleDevelopInsById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<GachaRoleDevelopIns>? GetGachaRoleDevelopInsByRoleId(int roleId)
	{
		return ConfigGachaRoleDevelopInsByRoleId.GetConfigList(roleId, true);
	}

	public Nullable GetGachaRoleDevelopInsByDungeonId(int dungeon)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGachaRoleDevelopInsByDungeonDetection.GetConfig(dungeon, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<RegressTrialRole>? GetTrialRolesByActivityId(int activityId)
	{
		return ConfigRegressTrialRoleByActivityId.GetConfigList(activityId, true);
	}

	public List<int> GetTrialRoleGroupIds(int activityId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<(int, int)> list = new List<(int, int)>();
		foreach (RegressTrialRole item in GetTrialRolesByActivityId(activityId) ?? new List<RegressTrialRole>())
		{
			RegressTrialRole current = item;
			if (current.TrialRoleGroupId != 0)
			{
				list.Add((current.Id, current.TrialRoleGroupId));
			}
		}
		list.Sort(((int Id, int GroupId) a, (int Id, int GroupId) b) => a.Id.CompareTo(b.Id));
		List<int> list2 = new List<int>(list.Count);
		foreach (var item2 in list)
		{
			if (!list2.Contains(item2.Item2))
			{
				list2.Add(item2.Item2);
			}
		}
		return list2;
	}

	public Dictionary<int, string> GetTrialRoleUnlockDesc(int activityId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (RegressTrialRole item in GetTrialRolesByActivityId(activityId) ?? new List<RegressTrialRole>())
		{
			RegressTrialRole current = item;
			Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(current.ConditionGroup);
			if (conditionGroupConfig.HasValue)
			{
				ConditionGroup value = conditionGroupConfig.Value;
				string hintText = value.HintText;
				dictionary[current.TrialRoleGroupId] = hintText;
			}
		}
		return dictionary;
	}

	public static ActivityRegressConfig GetOrCreateInstance()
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
		_Instance = new ActivityRegressConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRegressConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
