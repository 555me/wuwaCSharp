using System;
using System.Collections.Generic;
using Aki.Config;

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
