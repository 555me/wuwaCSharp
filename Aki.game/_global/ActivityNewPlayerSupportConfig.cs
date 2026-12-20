using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityNewPlayerSupportConfig : ConfigBase
{
	private static ActivityNewPlayerSupportConfig? _Instance;

	public static ActivityNewPlayerSupportConfig Instance => _Instance;

	public NewPlayerSupportTask GetTaskConfig(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigNewPlayerSupportTaskById.GetConfig(id, true).Value;
	}

	public IReadOnlyList<NewPlayerSupportTask>? GetAllTaskConfigs()
	{
		return ConfigNewPlayerSupportTaskAll.GetConfigList(true);
	}

	public List<int> GetTrialRoleGroupIds(int activityId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		List<(int, int)> list = new List<(int, int)>();
		foreach (NewPlayerSupportTask item in GetAllTaskConfigs() ?? Array.Empty<NewPlayerSupportTask>())
		{
			NewPlayerSupportTask current = item;
			if (current.ActivityId == activityId && current.TrialRoleGroupId != 0)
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
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (NewPlayerSupportTask item in GetAllTaskConfigs() ?? Array.Empty<NewPlayerSupportTask>())
		{
			NewPlayerSupportTask current = item;
			if (current.ActivityId == activityId && current.TrialRoleGroupId != 0)
			{
				Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(current.ConditionGroup);
				object obj;
				if (!conditionGroupConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					ConditionGroup valueOrDefault = conditionGroupConfig.GetValueOrDefault();
					obj = valueOrDefault.HintText;
				}
				if (obj == null)
				{
					obj = "";
				}
				string value = (string)obj;
				dictionary[current.TrialRoleGroupId] = value;
			}
		}
		return dictionary;
	}

	public Nullable GetConditionGroup(int conditionId)
	{
		return ConfigConditionGroupById.GetConfig(conditionId, true);
	}

	public static ActivityNewPlayerSupportConfig GetOrCreateInstance()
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
		_Instance = new ActivityNewPlayerSupportConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityNewPlayerSupportConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
