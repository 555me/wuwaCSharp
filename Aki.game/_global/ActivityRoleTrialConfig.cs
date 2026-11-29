using System;
using Aki.Config;

[Config(0)]
public class ActivityRoleTrialConfig : ConfigBase
{
	private static ActivityRoleTrialConfig? _Instance;

	public static ActivityRoleTrialConfig Instance => _Instance;

	public Nullable GetRoleTrialActivityConfig(int activityId)
	{
		return ConfigRoleTrialActivityById.GetConfig(activityId, true);
	}

	public Nullable GetRoleTrialInfoConfigByRoleId(int id)
	{
		return ConfigRoleTrialInfoById.GetConfig(id, true);
	}

	public Nullable GetRoleTrialRoleConfigByRoleId(int roleId)
	{
		return ConfigRoleTrialRoleConfigByRoleId.GetConfig(roleId, true);
	}

	public Nullable GetRoleTrialUiConfigById(int configId)
	{
		return ConfigRoleTrialUiConfigById.GetConfig(configId, true);
	}

	public static ActivityRoleTrialConfig GetOrCreateInstance()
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
		_Instance = new ActivityRoleTrialConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRoleTrialConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
