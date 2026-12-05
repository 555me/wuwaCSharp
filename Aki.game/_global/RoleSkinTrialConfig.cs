using System;
using Aki.Config;

[Config(0)]
public class RoleSkinTrialConfig : ConfigBase
{
	private static RoleSkinTrialConfig? _Instance;

	public static RoleSkinTrialConfig Instance => _Instance;

	public Nullable GetRoleSkinTrialInfoByRoleId(int roleId)
	{
		return ConfigRoleSkinTrialInfoByRoleId.GetConfig(roleId, true);
	}

	public Nullable GetRoleSkinTrialInfoById(int id)
	{
		return ConfigRoleSkinTrialInfoById.GetConfig(id, true);
	}

	public Nullable GetRoleSkinTrialActivityByActivityId(int activityId)
	{
		return ConfigRoleSkinTrialActivityById.GetConfig(activityId, true);
	}

	public Nullable GetRoleSkinTrialUiConfigById(int id)
	{
		return ConfigRoleSkinTrialUiConfigById.GetConfig(id, true);
	}

	public static RoleSkinTrialConfig GetOrCreateInstance()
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
		_Instance = new RoleSkinTrialConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleSkinTrialConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
