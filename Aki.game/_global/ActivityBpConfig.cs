using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityBpConfig : ConfigBase
{
	private static ActivityBpConfig? _Instance;

	public static ActivityBpConfig Instance => _Instance;

	public ActivityBpRewardConfig? GetActivity(int activityId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		if (activityId <= 0)
		{
			return null;
		}
		Nullable config = ConfigCommonActivityRewardById.GetConfig(activityId, true);
		if (!config.HasValue)
		{
			return null;
		}
		CommonActivityReward value = config.Value;
		IReadOnlyList<CommonActivityBpLevel> configList = ConfigCommonActivityBpLevelByGroupId.GetConfigList(value.BpGroup, true);
		if (configList == null)
		{
			return null;
		}
		List<ActivityBpLevelConfig> list = new List<ActivityBpLevelConfig>(configList.Count);
		foreach (CommonActivityBpLevel item in configList)
		{
			list.Add(CreateLevelConfig(item));
		}
		list.Sort((ActivityBpLevelConfig left, ActivityBpLevelConfig right) =>
		{
			int num = left.Level.CompareTo(right.Level);
			return (num == 0) ? left.Id.CompareTo(right.Id) : num;
		});
		List<int> list2 = CopyIds(value.TaskGroupListLength, (Func<int, int>)((CommonActivityReward)(object)value).TaskGroupList);
		List<ActivityBpTaskGroupConfig> list3 = new List<ActivityBpTaskGroupConfig>(list2.Count);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item2 in list2)
		{
			if (hashSet.Add(item2))
			{
				Nullable config2 = ConfigCommonActivityTaskGroupById.GetConfig(item2, true);
				if (!config2.HasValue)
				{
					return null;
				}
				CommonActivityTaskGroup value2 = config2.Value;
				list3.Add(new ActivityBpTaskGroupConfig(value2.Id, value2.SortId, value2.TypeName ?? string.Empty));
			}
		}
		list3.Sort((ActivityBpTaskGroupConfig left, ActivityBpTaskGroupConfig right) =>
		{
			int num = left.SortId.CompareTo(right.SortId);
			return (num == 0) ? left.Id.CompareTo(right.Id) : num;
		});
		List<ActivityBpTaskConfig> list4 = new List<ActivityBpTaskConfig>();
		foreach (ActivityBpTaskGroupConfig item3 in list3)
		{
			IReadOnlyList<CommonActivityTask> configList2 = ConfigCommonActivityTaskByGroupId.GetConfigList(item3.Id, true);
			if (configList2 == null)
			{
				return null;
			}
			List<ActivityBpTaskConfig> list5 = new List<ActivityBpTaskConfig>(configList2.Count);
			foreach (CommonActivityTask item4 in configList2)
			{
				list5.Add(CreateTaskConfig(item4));
			}
			list5.Sort((ActivityBpTaskConfig left, ActivityBpTaskConfig right) => left.Id.CompareTo(right.Id));
			list4.AddRange(list5);
		}
		return new ActivityBpRewardConfig(value.Id, value.BpExpItemId, value.BpGroup, CopyIds(value.BpPreviewLimitRewardListLength, (Func<int, int>)((CommonActivityReward)(object)value).BpPreviewLimitRewardList), CopyStrings(value.LimitPreviewPicListLength, (Func<int, string?>)((CommonActivityReward)(object)value).LimitPreviewPicList), CopyIds(value.BpPreviewRewardListLength, (Func<int, int>)((CommonActivityReward)(object)value).BpPreviewRewardList), CopyStrings(value.PreviewPicListLength, (Func<int, string?>)((CommonActivityReward)(object)value).PreviewPicList), list2, list, list3, list4);
	}

	public ActivityBpLevelConfig? GetBpLevel(int activityId, int rewardId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigCommonActivityRewardById.GetConfig(activityId, true);
		if (!config.HasValue || rewardId <= 0)
		{
			return null;
		}
		CommonActivityReward value = config.Value;
		IReadOnlyList<CommonActivityBpLevel> configList = ConfigCommonActivityBpLevelByGroupId.GetConfigList(value.BpGroup, true);
		if (configList == null)
		{
			return null;
		}
		foreach (CommonActivityBpLevel item in configList)
		{
			CommonActivityBpLevel current = item;
			if (current.Id == rewardId)
			{
				return CreateLevelConfig(current);
			}
		}
		return null;
	}

	public ActivityBpTaskConfig? GetTask(int activityId, int taskId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (activityId <= 0 || taskId <= 0)
		{
			return null;
		}
		Nullable config = ConfigCommonActivityRewardById.GetConfig(activityId, true);
		if (!config.HasValue)
		{
			return null;
		}
		Nullable config2 = ConfigCommonActivityTaskById.GetConfig(taskId, true);
		if (!config2.HasValue)
		{
			return null;
		}
		CommonActivityReward value = config.Value;
		for (int i = 0; i < value.TaskGroupListLength; i++)
		{
			int num = value.TaskGroupList(i);
			CommonActivityTask value2 = config2.Value;
			if (num == value2.GruopId)
			{
				return CreateTaskConfig(config2.Value);
			}
		}
		return null;
	}

	private static ActivityBpLevelConfig CreateLevelConfig(CommonActivityBpLevel row)
	{
		return new ActivityBpLevelConfig(row.Id, row.Level, row.NeedExp, row.LimitSaveBit, row.PaidSaveBit, row.LimitDropId, row.PaidDropId, row.IsGrand);
	}

	private static ActivityBpTaskConfig CreateTaskConfig(CommonActivityTask row)
	{
		return new ActivityBpTaskConfig(row.Id, row.GruopId, row.SaveBit, row.ProgressCondition, row.DropId, row.MaxRepeatTimes, row.DescType, row.Desc ?? string.Empty, row.DescParams ?? string.Empty);
	}

	private static List<int> CopyIds(int count, Func<int, int> getId)
	{
		List<int> list = new List<int>(count);
		for (int i = 0; i < count; i++)
		{
			list.Add(getId(i));
		}
		return list;
	}

	private static List<string> CopyStrings(int count, Func<int, string?> getString)
	{
		List<string> list = new List<string>(count);
		for (int i = 0; i < count; i++)
		{
			list.Add(getString(i) ?? string.Empty);
		}
		return list;
	}

	public static ActivityBpConfig GetOrCreateInstance()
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
		_Instance = new ActivityBpConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityBpConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
