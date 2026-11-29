using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

[Config(0)]
public class CoopConfig : ConfigBase
{
	private static CoopConfig? _Instance;

	public static CoopConfig Instance => _Instance;

	public Nullable GetCoopConfigById(int id)
	{
		return ConfigCoopRoleLevelByID.GetConfig(id, true);
	}

	public IReadOnlyList<CoopRoleLevel>? GetCoopConfigAllLevel(int activityId, int roleId)
	{
		return ConfigCoopRoleLevelAllLevelData.GetConfigList(activityId, roleId, true);
	}

	public Nullable GetCoopRoleConfigByRoleId(int roleId)
	{
		return ConfigCoopRoleByRoleId.GetConfig(roleId, true);
	}

	public Nullable GetCoopSpRewardConfigById(int id)
	{
		return ConfigCoopSpRewardById.GetConfig(id, true);
	}

	public IReadOnlyList<CoopSpReward>? GetCoopSpRewardConfigByActivityId(int activityId)
	{
		return ConfigCoopSpRewardListByActivityId.GetConfigList(activityId, true);
	}

	public Nullable GetCoopTaskConfigById(int id)
	{
		return ConfigCoopTaskConfigByID.GetConfig(id, true);
	}

	public static CoopConfig GetOrCreateInstance()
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
		_Instance = new CoopConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CoopConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
