using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinReward;

[Config(0)]
public class ActivityRoleSkinRewardConfig : ConfigBase
{
	private static ActivityRoleSkinRewardConfig? _Instance;

	public static ActivityRoleSkinRewardConfig Instance => _Instance;

	public Nullable GetActivityConfig(int activityId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSkinRewardActivityRewardByActivityId.GetConfig(activityId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public static ActivityRoleSkinRewardConfig GetOrCreateInstance()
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
		_Instance = new ActivityRoleSkinRewardConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRoleSkinRewardConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
