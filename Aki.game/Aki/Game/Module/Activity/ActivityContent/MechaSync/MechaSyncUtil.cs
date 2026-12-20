using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync;

public static class MechaSyncUtil
{
	public static List<MechaSyncLevels> GetLevelsByActivityId(int activityId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<MechaSyncLevels> list = new List<MechaSyncLevels>();
		foreach (MechaSyncLevels allMechaSyncLevel in MechaSyncConfig.Instance.GetAllMechaSyncLevels())
		{
			MechaSyncLevels current = allMechaSyncLevel;
			if (current.ActivityId == activityId)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public static List<MechaSyncTask> GetTasksByActivityId(int activityId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<MechaSyncTask> list = new List<MechaSyncTask>();
		foreach (MechaSyncTask allMechaSyncTask in MechaSyncConfig.Instance.GetAllMechaSyncTasks())
		{
			MechaSyncTask current = allMechaSyncTask;
			if (current.ActivityId == activityId)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public static void SortTasksByState(List<ConditionTask> tasks)
	{
		tasks.Sort((ConditionTask a, ConditionTask b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			int num = GetTaskStatePriority(a.Status) - GetTaskStatePriority(b.Status);
			return (num == 0) ? a.Id.CompareTo(b.Id) : num;
		});
	}

	private static int GetTaskStatePriority(ConditionTaskState status)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		if ((int)status != 0)
		{
			if ((int)status == 1)
			{
				return 0;
			}
			return 2;
		}
		return 1;
	}

	public static bool IsLastLevel(int levelId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (MechaSyncLevels allMechaSyncLevel in MechaSyncConfig.Instance.GetAllMechaSyncLevels())
		{
			MechaSyncLevels current = allMechaSyncLevel;
			if (current.PreLevelId == levelId)
			{
				return false;
			}
		}
		return true;
	}

	public static string GetLevelNameKey(int levelId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaSyncLevels = MechaSyncConfig.Instance.GetMechaSyncLevels(levelId);
		if (!mechaSyncLevels.HasValue)
		{
			return string.Empty;
		}
		InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
		MechaSyncLevels value = mechaSyncLevels.Value;
		Nullable config = instance.GetConfig(value.InstId);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.MapName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static int GetDefaultMechaId(int activityId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaSyncActivity = MechaSyncConfig.Instance.GetMechaSyncActivity(activityId);
		if (!mechaSyncActivity.HasValue)
		{
			return 0;
		}
		MechaSynActivity value = mechaSyncActivity.Value;
		return value.DefaultMecha;
	}

	public static string GetMainRoleIconPath(int roleId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (roleId == 0)
		{
			return string.Empty;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		object obj;
		if (!roleConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			obj = valueOrDefault.RoleHeadIconCircle;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static string GetMainMechaIconPath(int modelId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigMechaModelById.GetConfig(modelId, true);
		if (!config.HasValue)
		{
			return string.Empty;
		}
		MechaModel value = config.Value;
		int bindToRole = value.BindToRole;
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(bindToRole);
		object obj;
		if (!roleConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			obj = valueOrDefault.RoleHeadIconCircle;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public static bool IsLevelPassed(MechaSyncLevelInfo? levelInfo)
	{
		if (levelInfo == null)
		{
			return false;
		}
		return levelInfo.BestScore > 0;
	}

	public static EMechaSyncLevelLockState GetLevelLockState(MechaSyncLevelInfo levelInfo, ActivityMechaSyncData? activityData)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!IsLevelLocked(levelInfo))
		{
			return EMechaSyncLevelLockState.None;
		}
		EMechaSyncLevelLockState eMechaSyncLevelLockState = ((GetLevelUnlockRemainTime(levelInfo) > 0.0) ? EMechaSyncLevelLockState.Time : EMechaSyncLevelLockState.None);
		Nullable mechaSyncLevels = MechaSyncConfig.Instance.GetMechaSyncLevels(levelInfo.LevelId);
		int num;
		if (!mechaSyncLevels.HasValue)
		{
			num = 0;
		}
		else
		{
			MechaSyncLevels valueOrDefault = mechaSyncLevels.GetValueOrDefault();
			num = valueOrDefault.PreLevelId;
		}
		int num2 = num;
		if (num2 > 0 && !IsLevelPassed(activityData?.GetLevelInfo(num2)))
		{
			eMechaSyncLevelLockState |= EMechaSyncLevelLockState.FormerLevel;
		}
		return eMechaSyncLevelLockState;
	}

	public static bool HasClaimableTaskReward(List<ConditionTask> conditionTasks)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		foreach (ConditionTask conditionTask in conditionTasks)
		{
			if ((int)conditionTask.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsAllTaskRewardTaken(int activityId, List<ConditionTask> conditionTasks)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		List<MechaSyncTask> tasksByActivityId = GetTasksByActivityId(activityId);
		if (tasksByActivityId.Count == 0)
		{
			return false;
		}
		foreach (MechaSyncTask item in tasksByActivityId)
		{
			MechaSyncTask current = item;
			int configTaskId = current.Id;
			int num = conditionTasks.FindIndex((ConditionTask task) => task.Id == configTaskId);
			if (num < 0 || (int)conditionTasks[num].Status != 2)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsLevelLocked(MechaSyncLevelInfo levelInfo)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (!IsLevelPassed(levelInfo))
		{
			if ((int)levelInfo.State != 0)
			{
				return GetLevelUnlockRemainTime(levelInfo) > 0.0;
			}
			return true;
		}
		return false;
	}

	public static bool IsLevelUnlockedNotPassed(MechaSyncLevelInfo levelInfo)
	{
		if (!IsLevelPassed(levelInfo))
		{
			return !IsLevelLocked(levelInfo);
		}
		return false;
	}

	public static double GetLevelUnlockRemainTime(MechaSyncLevelInfo levelInfo)
	{
		return ((double)levelInfo.UnlockTime - TimeUtil.Instance.GetServerTimeStamp()) * TimeUtil.Instance.Millisecond;
	}
}
