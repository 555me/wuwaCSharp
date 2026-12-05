using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;

[Config(0)]
public class ActivityPreWarmConfig : ConfigBase
{
	private static ActivityPreWarmConfig? _Instance;

	public static ActivityPreWarmConfig Instance => _Instance;

	public Nullable GetPreWarmConfig(int id)
	{
		return ConfigPreHeatTaskActivityById.GetConfig(id, true);
	}

	public static ActivityPreWarmConfig GetOrCreateInstance()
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
		_Instance = new ActivityPreWarmConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityPreWarmConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
