using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.RoleUi;

[Config(0)]
public class TrialRoleConfig : ConfigBase
{
	private static TrialRoleConfig? _Instance;

	public static TrialRoleConfig Instance => _Instance;

	public Nullable GetTrialRoleConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTrialRoleInfoById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<TrialRoleInfo>? GetTrialRoleConfigsByGroupId(int id)
	{
		return ConfigTrialRoleInfoByGroupId.GetConfigList(id, true);
	}

	public IReadOnlyList<TrialRoleInfo> GetTrialRoleConfigListByType(ETrialRoleType trialRoleType)
	{
		return ConfigTrialRoleInfoByType.GetConfigList((int)trialRoleType, true) ?? new List<TrialRoleInfo>();
	}

	public Dictionary<int, List<TrialRoleInfo>> GetTrialRoleAllConfigByType(ETrialRoleType trialRoleType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, List<TrialRoleInfo>> dictionary = new Dictionary<int, List<TrialRoleInfo>>();
		foreach (TrialRoleInfo item in GetTrialRoleConfigListByType(trialRoleType))
		{
			TrialRoleInfo current = item;
			int groupId = current.GroupId;
			if (!dictionary.ContainsKey(groupId))
			{
				dictionary[groupId] = new List<TrialRoleInfo>();
			}
			dictionary[groupId].Add(current);
		}
		foreach (KeyValuePair<int, List<TrialRoleInfo>> item2 in dictionary)
		{
			item2.Value.Sort((TrialRoleInfo a, TrialRoleInfo b) => a.WorldLevel - b.WorldLevel);
		}
		return dictionary;
	}

	public Nullable GetRoleConfigByTrialRoleId(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialRoleConfig = GetTrialRoleConfig(id);
		if (!trialRoleConfig.HasValue)
		{
			return null;
		}
		TrialRoleInfo value = trialRoleConfig.Value;
		Nullable config = ConfigRoleInfoById.GetConfig(value.ParentId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public Nullable GetRoleConfigByGroupId(int id)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TrialRoleInfo> trialRoleConfigsByGroupId = GetTrialRoleConfigsByGroupId(id);
		if (trialRoleConfigsByGroupId == null || trialRoleConfigsByGroupId.Count == 0)
		{
			return null;
		}
		RoleConfig instance = RoleConfig.Instance;
		Nullable val;
		if (instance == null)
		{
			val = null;
		}
		else
		{
			TrialRoleInfo val2 = trialRoleConfigsByGroupId[0];
			val = instance.GetRoleConfig(val2.ParentId);
		}
		Nullable val3 = val;
		if (val3.HasValue)
		{
			return val3.Value;
		}
		return null;
	}

	public int? GetTrialRoleGroupId(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable trialRoleConfig = GetTrialRoleConfig(id);
		if (!trialRoleConfig.HasValue)
		{
			return null;
		}
		TrialRoleInfo valueOrDefault = trialRoleConfig.GetValueOrDefault();
		return valueOrDefault.GroupId;
	}

	public int? GetLowestWorldLevelTrialRoleIdByGroupId(int groupId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TrialRoleInfo> trialRoleConfigsByGroupId = GetTrialRoleConfigsByGroupId(groupId);
		if (trialRoleConfigsByGroupId == null || trialRoleConfigsByGroupId.Count == 0)
		{
			return null;
		}
		TrialRoleInfo val = trialRoleConfigsByGroupId[0];
		for (int i = 1; i < trialRoleConfigsByGroupId.Count; i++)
		{
			TrialRoleInfo val2 = trialRoleConfigsByGroupId[i];
			if (val2.WorldLevel < val.WorldLevel)
			{
				val = trialRoleConfigsByGroupId[i];
			}
		}
		return val.Id;
	}

	public List<ITrialRoleCreateData> BuildTrialRoleCreateDataList(IEnumerable<NewTrialRoleInfo> unlockedRoleList, IEnumerable<int> activityGroupIds)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<int> list = new List<int>();
		foreach (NewTrialRoleInfo unlockedRole in unlockedRoleList)
		{
			int? trialRoleGroupId = GetTrialRoleGroupId(unlockedRole.TrialRoleId);
			if (trialRoleGroupId.HasValue)
			{
				dictionary[trialRoleGroupId.Value] = unlockedRole.TrialRoleId;
			}
			else
			{
				list.Add(unlockedRole.TrialRoleId);
			}
		}
		List<ITrialRoleCreateData> list2 = new List<ITrialRoleCreateData>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int activityGroupId in activityGroupIds)
		{
			if (activityGroupId == 0 || !hashSet.Add(activityGroupId))
			{
				continue;
			}
			if (dictionary.TryGetValue(activityGroupId, out var value))
			{
				list2.Add(new TrialRoleCreateData
				{
					TrialRoleId = value,
					IsUnlocked = true
				});
				continue;
			}
			int? lowestWorldLevelTrialRoleIdByGroupId = GetLowestWorldLevelTrialRoleIdByGroupId(activityGroupId);
			if (lowestWorldLevelTrialRoleIdByGroupId.HasValue)
			{
				list2.Add(new TrialRoleCreateData
				{
					TrialRoleId = lowestWorldLevelTrialRoleIdByGroupId.Value,
					IsUnlocked = false
				});
			}
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (hashSet.Add(item.Key))
			{
				list2.Add(new TrialRoleCreateData
				{
					TrialRoleId = item.Value,
					IsUnlocked = true
				});
			}
		}
		foreach (int item2 in list)
		{
			list2.Add(new TrialRoleCreateData
			{
				TrialRoleId = item2,
				IsUnlocked = true
			});
		}
		return list2;
	}

	public static TrialRoleConfig GetOrCreateInstance()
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
		_Instance = new TrialRoleConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TrialRoleConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
