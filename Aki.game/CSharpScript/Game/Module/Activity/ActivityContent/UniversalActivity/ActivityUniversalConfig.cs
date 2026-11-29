using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalActivity;

[Config(0)]
public class ActivityUniversalConfig : ConfigBase
{
	private static ActivityUniversalConfig? _Instance;

	public static ActivityUniversalConfig Instance => _Instance;

	public Nullable GetActivityUniversalConfig(int activityId)
	{
		return ConfigUniversalActivityById.GetConfig(activityId, true);
	}

	public static ActivityUniversalConfig GetOrCreateInstance()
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
		_Instance = new ActivityUniversalConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityUniversalConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
