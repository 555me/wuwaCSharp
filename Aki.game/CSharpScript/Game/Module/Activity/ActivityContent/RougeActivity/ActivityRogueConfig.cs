using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;

[Config(0)]
public class ActivityRogueConfig : ConfigBase
{
	private static ActivityRogueConfig? _Instance;

	public static ActivityRogueConfig Instance => _Instance;

	public Nullable GetActivityUniversalConfig(int activityId)
	{
		return ConfigRogueActivityById.GetConfig(activityId, true) ?? ((Nullable)null);
	}

	public static ActivityRogueConfig GetOrCreateInstance()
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
		_Instance = new ActivityRogueConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRogueConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
