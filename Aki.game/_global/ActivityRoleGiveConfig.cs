using System;

[Config(0)]
public class ActivityRoleGiveConfig : ConfigBase
{
	private static ActivityRoleGiveConfig? _Instance;

	public static ActivityRoleGiveConfig Instance => _Instance;

	public Nullable GetActivityUniversalConfig(int activityId)
	{
		return null;
	}

	public static ActivityRoleGiveConfig GetOrCreateInstance()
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
		_Instance = new ActivityRoleGiveConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRoleGiveConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
