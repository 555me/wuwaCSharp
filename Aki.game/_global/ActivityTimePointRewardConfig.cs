using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityTimePointRewardConfig : ConfigBase
{
	private static ActivityTimePointRewardConfig? _Instance;

	public static ActivityTimePointRewardConfig Instance => _Instance;

	public Nullable GetTimePointRewardById(int id)
	{
		return ConfigTimePointRewardActivityById.GetConfig(id, true);
	}

	public Nullable GetConfigByActivityId(int actId)
	{
		return ConfigTimePointRewardConfigByActivityId.GetConfig(actId, true);
	}

	public IReadOnlyList<TimePointRewardActivity>? GetTimePointRewardListByActivityId(int actId)
	{
		return ConfigTimePointRewardActivityByActivityId.GetConfigList(actId, true);
	}

	public static ActivityTimePointRewardConfig GetOrCreateInstance()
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
		_Instance = new ActivityTimePointRewardConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityTimePointRewardConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
