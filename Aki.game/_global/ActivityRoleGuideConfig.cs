using System;
using Aki.Config;

[Config(0)]
public class ActivityRoleGuideConfig : ConfigBase
{
	private static ActivityRoleGuideConfig? _Instance;

	public static ActivityRoleGuideConfig Instance => _Instance;

	public Nullable GetRoleTrialActivityConfig(int activityId)
	{
		return ConfigRoleGuideActivityById.GetConfig(activityId, true);
	}

	public static ActivityRoleGuideConfig GetOrCreateInstance()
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
		_Instance = new ActivityRoleGuideConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRoleGuideConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
