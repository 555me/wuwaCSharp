using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoDevelop;

[Config(0)]
public class ActivityMotorDevelopConfig : ConfigBase
{
	private static ActivityMotorDevelopConfig? _Instance;

	public static ActivityMotorDevelopConfig Instance => _Instance;

	public Nullable GetActivityDataById(int id)
	{
		return ConfigMotorDevelopActivityByActivityId.GetConfig(id, true);
	}

	public Nullable GetMotorDevelopTaskById(int id)
	{
		return ConfigMotorDevelopTaskByTaskId.GetConfig(id, true);
	}

	public static ActivityMotorDevelopConfig GetOrCreateInstance()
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
		_Instance = new ActivityMotorDevelopConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMotorDevelopConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
