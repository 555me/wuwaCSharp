using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;

namespace CSharpScript.Game.Module.FlagChallenge;

[Model(0)]
public class FlagChallengeModel : ModelBase
{
	private readonly Dictionary<int, FlagChallengeData> FlagChallengeDataMap = new Dictionary<int, FlagChallengeData>();

	private readonly Dictionary<int, Dictionary<int, int>> LevelExpCache = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<int, int> MaxLevelCache = new Dictionary<int, int>();

	private readonly Dictionary<int, int> MaxLevelExpCache = new Dictionary<int, int>();

	private readonly HashSet<int> UnlockedTeleportId = new HashSet<int>();

	private static FlagChallengeModel? _Instance;

	public static FlagChallengeModel Instance => _Instance;

	public void ParseActivityData(int activityId, FlagChallengeActivityInfo activityData)
	{
		if (!FlagChallengeDataMap.TryGetValue(activityId, out FlagChallengeData value))
		{
			value = new FlagChallengeData();
			value.ActivityId = activityId;
			FlagChallengeDataMap[activityId] = value;
		}
		value.ParseActivityData(activityData);
		UpdateTeleportData((IList<int>)activityData.UnlockTeleporterId);
	}

	public FlagChallengeData? GetFlagChallengeData(int activityId)
	{
		FlagChallengeDataMap.TryGetValue(activityId, out FlagChallengeData value);
		return value;
	}

	public void UpdateTaskData(IList<ConditionTask> tasks)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		foreach (ConditionTask task in tasks)
		{
			Nullable taskConfig = FlagChallengeConfig.Instance.GetTaskConfig(task.Id);
			FlagChallengeTask value = taskConfig.Value;
			GetFlagChallengeData(value.ActivityId)?.UpdateTaskData(task);
		}
	}

	public void UpdateLevelData(IList<FlagChallengeLevelInfo> levels)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		foreach (FlagChallengeLevelInfo level in levels)
		{
			Nullable levelConfig = FlagChallengeConfig.Instance.GetLevelConfig(level.Id);
			FlagChallengeLevel value = levelConfig.Value;
			GetFlagChallengeData(value.ActivityId)?.UpdateLevelData(level);
		}
	}

	public void UpdateStrongholdData(IList<FlagStrongholdInfo> strongholds)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		foreach (FlagStrongholdInfo stronghold in strongholds)
		{
			Nullable strongholdConfig = FlagChallengeConfig.Instance.GetStrongholdConfig(stronghold.Id);
			FlagChallengeConfig instance = FlagChallengeConfig.Instance;
			FlagStronghold value = strongholdConfig.Value;
			Nullable levelConfig = instance.GetLevelConfig(value.ChallengeLevelId);
			FlagChallengeLevel value2 = levelConfig.Value;
			FlagChallengeData? flagChallengeData = GetFlagChallengeData(value2.ActivityId);
			if (flagChallengeData != null)
			{
				value2 = levelConfig.Value;
				flagChallengeData.UpdateStrongholdData(value2.Id, stronghold);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnFlagChallengeUpdateStrongholdData);
	}

	public FlagChallengeStrongholdData? GetStrongholdData(int strongholdId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Nullable strongholdConfig = FlagChallengeConfig.Instance.GetStrongholdConfig(strongholdId);
		FlagChallengeConfig instance = FlagChallengeConfig.Instance;
		FlagStronghold value = strongholdConfig.Value;
		Nullable levelConfig = instance.GetLevelConfig(value.ChallengeLevelId);
		FlagChallengeLevel value2 = levelConfig.Value;
		return GetFlagChallengeData(value2.ActivityId)?.GetStrongholdData(strongholdId);
	}

	public void UpdateRoleLevelData(int activityId, FlagChallengeRoleLevelInfo roleLevel)
	{
		GetFlagChallengeData(activityId).UpdateRoleLevelData(roleLevel);
	}

	public bool CheckActivityTabRedoDotState(int activityId)
	{
		if (!HasCanReceiveTask(activityId))
		{
			return HasNewUnlockLevel(activityId);
		}
		return true;
	}

	public bool HasCanReceiveTask(int activityId)
	{
		return GetFlagChallengeData(activityId)?.HasCanReceiveTask() ?? false;
	}

	public void SaveFormationInfo(int activityId, HashSet<int> roleIdSet)
	{
		GetFlagChallengeData(activityId)?.SaveFormationInfo(roleIdSet);
	}

	public bool HasNewUnlockLevel(int activityId)
	{
		return GetFlagChallengeData(activityId)?.HasLevelNewlyUnlocked() ?? false;
	}

	public EFlagChallengeLevelDiffType GetLevelDiffType(int activityId, int compareLevel, int? playerLevel = null)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		int num = (playerLevel ?? GetFixedLevel(activityId)) - compareLevel;
		IReadOnlyList<FlagChallengeLevelDiffShow> levelDiffShowConfigList = FlagChallengeConfig.Instance.GetLevelDiffShowConfigList();
		EFlagChallengeLevelDiffType eFlagChallengeLevelDiffType = EFlagChallengeLevelDiffType.Easy;
		if (levelDiffShowConfigList == null)
		{
			return eFlagChallengeLevelDiffType;
		}
		foreach (FlagChallengeLevelDiffShow item in levelDiffShowConfigList)
		{
			FlagChallengeLevelDiffShow current = item;
			if (num >= current.LevelDiffLower && num < current.LevelDiffUpper)
			{
				eFlagChallengeLevelDiffType = (EFlagChallengeLevelDiffType)current.LevelPattern;
				if (eFlagChallengeLevelDiffType > EFlagChallengeLevelDiffType.Hard)
				{
					eFlagChallengeLevelDiffType = EFlagChallengeLevelDiffType.Hard;
				}
				else if (eFlagChallengeLevelDiffType < EFlagChallengeLevelDiffType.Easy)
				{
					eFlagChallengeLevelDiffType = EFlagChallengeLevelDiffType.Easy;
				}
				break;
			}
		}
		return eFlagChallengeLevelDiffType;
	}

	public int GetLevelRecommendStrongholdId(int activityId, int levelId, int[]? preferAreaIds = null)
	{
		FlagChallengeData flagChallengeData = GetFlagChallengeData(activityId);
		if (preferAreaIds != null)
		{
			foreach (int areaId in preferAreaIds)
			{
				if (!flagChallengeData.IsAreaAllBossStrongholdPass(areaId))
				{
					return GetAreaRecommendStrongholdId(activityId, areaId);
				}
			}
		}
		List<FlagChallengeAreaData> levelAreaDataList = flagChallengeData.GetLevelAreaDataList(levelId);
		int count = levelAreaDataList.Count;
		for (int j = 0; j < levelAreaDataList.Count; j++)
		{
			FlagChallengeAreaData flagChallengeAreaData = levelAreaDataList[j];
			if (!flagChallengeData.IsAreaAllBossStrongholdPass(flagChallengeAreaData.Id) || j == count - 1)
			{
				return GetAreaRecommendStrongholdId(activityId, flagChallengeAreaData.Id);
			}
		}
		return flagChallengeData.GetLevelStrongholdDataList(levelId)[0].Id;
	}

	public int GetAreaRecommendStrongholdId(int activityId, int areaId)
	{
		List<FlagChallengeStrongholdData> areaStrongholdDataList = GetFlagChallengeData(activityId).GetAreaStrongholdDataList(areaId);
		bool flag = false;
		int? num = null;
		foreach (FlagChallengeStrongholdData item in areaStrongholdDataList)
		{
			if (item.IsBossStronghold())
			{
				continue;
			}
			if (!item.IsPass)
			{
				if (item.IsUnlocked())
				{
					return item.Id;
				}
				flag = true;
			}
			else
			{
				num = item.Id;
			}
		}
		if (flag && num.HasValue)
		{
			return num.Value;
		}
		foreach (FlagChallengeStrongholdData item2 in areaStrongholdDataList)
		{
			if (!item2.IsBossStronghold())
			{
				continue;
			}
			if (!item2.IsPass)
			{
				if (item2.IsUnlocked())
				{
					return item2.Id;
				}
			}
			else
			{
				num = item2.Id;
			}
		}
		if (num.HasValue)
		{
			return num.Value;
		}
		return areaStrongholdDataList[0].Id;
	}

	public int? GetRecommendLevel(int activityId, bool fallbackToDefault = true)
	{
		List<FlagChallengeLevelData> levelDataList = GetFlagChallengeData(activityId).GetLevelDataList();
		FlagChallengeLevelData flagChallengeLevelData = null;
		foreach (FlagChallengeLevelData item in levelDataList)
		{
			if (item.IsUnlocked())
			{
				return item.Id;
			}
			if (item.IsCompleted())
			{
				flagChallengeLevelData = item;
			}
		}
		if (fallbackToDefault)
		{
			return flagChallengeLevelData?.Id ?? levelDataList[0].Id;
		}
		return null;
	}

	public int GetFixedLevel(int activityId)
	{
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			return FlagChallengeBattleModel.Instance.GetFixedLevel();
		}
		return GetFlagChallengeData(activityId).GetFixedLevel();
	}

	public int GetFixedLevelExp(int activityId)
	{
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			return FlagChallengeBattleModel.Instance.GetFixedLevelExp();
		}
		return GetFlagChallengeData(activityId).GetFixedLevelExp();
	}

	public int GetCalculatedLevel(int activityId)
	{
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			return FlagChallengeBattleModel.Instance.GetCalculatedLevel();
		}
		return GetFlagChallengeData(activityId).GetFixedLevel();
	}

	public int GetCalculatedLevelExp(int activityId)
	{
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			return FlagChallengeBattleModel.Instance.GetCalculatedLevelExp();
		}
		return GetFlagChallengeData(activityId).GetFixedLevelExp();
	}

	public int GetTempLevel(int activityId)
	{
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			return FlagChallengeBattleModel.Instance.GetTempLevel();
		}
		return GetFlagChallengeData(activityId).GetTempLevel();
	}

	public int GetTempLevelExp(int activityId)
	{
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			return FlagChallengeBattleModel.Instance.GetTempLevelExp();
		}
		return GetFlagChallengeData(activityId).GetTempLevelExp();
	}

	public int GetTotalLevel(int activityId)
	{
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			return FlagChallengeBattleModel.Instance.GetTotalLevel();
		}
		return GetFlagChallengeData(activityId).GetTotalLevel();
	}

	public int GetTotalLevelExp(int activityId)
	{
		if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon)
		{
			return FlagChallengeBattleModel.Instance.GetTotalLevelExp();
		}
		return GetFlagChallengeData(activityId).GetTotalLevelExp();
	}

	public int GetLevelExp(int activityId, int level)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (!LevelExpCache.TryGetValue(activityId, out Dictionary<int, int> value))
		{
			value = new Dictionary<int, int>();
			LevelExpCache[activityId] = value;
		}
		if (value.TryGetValue(level, out var value2))
		{
			return value2;
		}
		Nullable roleLevelConfigByActivityIdAndLevel = FlagChallengeConfig.Instance.GetRoleLevelConfigByActivityIdAndLevel(activityId, level);
		Dictionary<int, int> dictionary = value;
		FlagChallengeRoleLevel value3 = roleLevelConfigByActivityIdAndLevel.Value;
		dictionary[level] = value3.Experience;
		value3 = roleLevelConfigByActivityIdAndLevel.Value;
		return value3.Experience;
	}

	public int GetMaxLevel(int activityId)
	{
		if (!MaxLevelCache.TryGetValue(activityId, out var value))
		{
			value = FlagChallengeConfig.Instance.GetRoleLevelConfigListByActivityId(activityId).Count - 1;
			MaxLevelCache[activityId] = value;
		}
		return value;
	}

	public int GetMaxLevelExp(int activityId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (!MaxLevelExpCache.TryGetValue(activityId, out var value))
		{
			int maxLevel = GetMaxLevel(activityId);
			FlagChallengeRoleLevel value2 = FlagChallengeConfig.Instance.GetRoleLevelConfigByActivityIdAndLevel(activityId, maxLevel).Value;
			value = value2.Experience;
			MaxLevelExpCache[activityId] = value;
		}
		return value;
	}

	public int GetTargetLevelUpExp(int activityId, int? targetLevel = null)
	{
		int num = targetLevel ?? GetFixedLevel(activityId);
		int maxLevel = GetMaxLevel(activityId);
		if (num >= maxLevel)
		{
			num = maxLevel - 1;
		}
		int levelExp = GetLevelExp(activityId, num);
		int levelExp2 = GetLevelExp(activityId, num + 1);
		return Math.Max(0, levelExp2 - levelExp);
	}

	public int GetTargetLevelExp(int activityId, int? targetLevel = null, int? targetLevelExp = null)
	{
		int num = targetLevel ?? GetFixedLevel(activityId);
		int num2 = targetLevelExp ?? GetFixedLevelExp(activityId);
		if (num == 1 || num == 0)
		{
			return num2;
		}
		if (num == GetMaxLevel(activityId))
		{
			return GetTargetLevelUpExp(activityId, num);
		}
		int levelExp = GetLevelExp(activityId, num);
		return Math.Max(0, num2 - levelExp);
	}

	public float GetTargetLevelExpProgress(int activityId, int? targetLevel = null, int? targetLevelExp = null)
	{
		int num = targetLevel ?? GetFixedLevel(activityId);
		if (num == GetMaxLevel(activityId))
		{
			return 1f;
		}
		int targetLevelExp2 = GetTargetLevelExp(activityId, targetLevel, targetLevelExp);
		int targetLevelUpExp = GetTargetLevelUpExp(activityId, num);
		if (targetLevelUpExp != 0)
		{
			return (float)targetLevelExp2 / (float)targetLevelUpExp;
		}
		return 0f;
	}

	public bool IsReachTargetLevel(int activityId, int targetLv)
	{
		return GetTotalLevel(activityId) >= targetLv;
	}

	public void UpdateTeleportData(IList<int> teleportIds)
	{
		foreach (int teleportId in teleportIds)
		{
			UnlockedTeleportId.Add(teleportId);
		}
	}

	public bool IsTeleportUnlock(int teleportId)
	{
		return UnlockedTeleportId.Contains(teleportId);
	}

	public List<FlagChallengeBuffAddItemData> GetAllRoleAttrAddList(int activityId)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		int totalLevel = GetTotalLevel(activityId);
		IReadOnlyList<FlagChallengeRoleGrowth> roleGrowthConfigListByActivityId = FlagChallengeConfig.Instance.GetRoleGrowthConfigListByActivityId(activityId);
		if (roleGrowthConfigListByActivityId == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "未找到角色成长配置", new ReadOnlySpan<(string, object)>(("ActivityId", (object)activityId)));
			return new List<FlagChallengeBuffAddItemData>();
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < roleGrowthConfigListByActivityId.Count; i++)
		{
			FlagChallengeRoleGrowth val = roleGrowthConfigListByActivityId[i];
			if (totalLevel <= val.Level)
			{
				break;
			}
			Nullable val2 = ((i + 1 < roleGrowthConfigListByActivityId.Count) ? new Nullable(roleGrowthConfigListByActivityId[i + 1]) : ((Nullable)null));
			int num4;
			if (!val2.HasValue)
			{
				num4 = totalLevel - val.Level;
			}
			else
			{
				FlagChallengeRoleGrowth value = val2.Value;
				num4 = Math.Min(totalLevel, value.Level) - val.Level;
			}
			int num5 = num4;
			num += val.LifeMaxRatio * num5;
			num2 += val.AtkRatio * num5;
			num3 += val.DefRatio * num5;
		}
		IReadOnlyList<int> allAttrAddIdList = FlagChallengeConfig.Instance.GetAllAttrAddIdList();
		List<int> list = new List<int> { num, num2, num3 };
		List<FlagChallengeBuffAddItemData> list2 = new List<FlagChallengeBuffAddItemData>();
		for (int j = 0; j < list.Count; j++)
		{
			int num6 = list[j];
			int id = allAttrAddIdList[j];
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(id);
			FlagChallengeBuffAddItemData flagChallengeBuffAddItemData = new FlagChallengeBuffAddItemData();
			object obj;
			PropertyIndex valueOrDefault;
			if (!propertyIndexInfo.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = propertyIndexInfo.GetValueOrDefault();
				obj = valueOrDefault.Icon;
			}
			if (obj == null)
			{
				obj = "";
			}
			flagChallengeBuffAddItemData.IconPath = (string)obj;
			object obj2;
			if (!propertyIndexInfo.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = propertyIndexInfo.GetValueOrDefault();
				obj2 = valueOrDefault.Name;
			}
			if (obj2 == null)
			{
				obj2 = "";
			}
			flagChallengeBuffAddItemData.NameKey = (string)obj2;
			flagChallengeBuffAddItemData.Value = $"+{num6 / 100}%";
			list2.Add(flagChallengeBuffAddItemData);
		}
		return list2;
	}

	public string GetAllRoleAttrAddDesc(int activityId)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FlagChallengeRoleGrowth> roleGrowthConfigListByActivityId = FlagChallengeConfig.Instance.GetRoleGrowthConfigListByActivityId(activityId);
		if (roleGrowthConfigListByActivityId == null)
		{
			Log.Instance.Error((ELogModule)330, (ELogAuthor)98, "未找到角色成长配置", new ReadOnlySpan<(string, object)>(("ActivityId", (object)activityId)));
			return "";
		}
		int num = GetTotalLevel(activityId) + 1;
		Nullable val = null;
		for (int num2 = roleGrowthConfigListByActivityId.Count - 1; num2 >= 0; num2--)
		{
			FlagChallengeRoleGrowth value = roleGrowthConfigListByActivityId[num2];
			if (num > value.Level)
			{
				val = value;
				break;
			}
		}
		if (!val.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ActivityId", activityId);
			buffer[1] = ("Level", num);
			instance.Error((ELogModule)330, (ELogAuthor)98, "未找到角色成长等级区间", (ReadOnlySpan<(string, object)>)buffer);
			return "";
		}
		FlagChallengeRoleGrowth value2 = val.Value;
		int value3 = value2.LifeMaxRatio / 100;
		value2 = val.Value;
		int value4 = value2.AtkRatio / 100;
		value2 = val.Value;
		int value5 = value2.DefRatio / 100;
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Morale_32_Buff_KeepLevel", (string)null), new string[3]
		{
			$"{value4}%",
			$"{value3}%",
			$"{value5}%"
		});
	}

	public static FlagChallengeModel GetOrCreateInstance()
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
		_Instance = new FlagChallengeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FlagChallengeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
