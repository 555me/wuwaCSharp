using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;

[Config(0)]
public class MoonSignInConfig : ConfigBase
{
	private static MoonSignInConfig? _Instance;

	public static MoonSignInConfig Instance => _Instance;

	public IReadOnlyList<PhaseOfMoon>? GetPhaseOfMoonList()
	{
		return ConfigPhaseOfMoonAll.GetConfigList(true);
	}

	public Nullable GetMoonSignReward(int activityId)
	{
		return ConfigMoonPhaseRewardByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetPhaseOfMoonById(int moonId)
	{
		return ConfigPhaseOfMoonById.GetConfig(moonId, true);
	}

	public Nullable GetMoonLabelById(int moonId)
	{
		return ConfigMoonLabelById.GetConfig(moonId, true);
	}

	public static MoonSignInConfig GetOrCreateInstance()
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
		_Instance = new MoonSignInConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoonSignInConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
