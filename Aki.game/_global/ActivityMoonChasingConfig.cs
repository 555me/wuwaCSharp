using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityMoonChasingConfig : ConfigBase
{
	private static ActivityMoonChasingConfig? _Instance;

	public static ActivityMoonChasingConfig Instance => _Instance;

	public Nullable GetActivityMoonChasingConfig(int activityId)
	{
		return ConfigTrackMoonActivityById.GetConfig(activityId, true);
	}

	public IReadOnlyList<TrackMoonActivityReward> GetAllActivityMoonChasingRewardConfig()
	{
		return ConfigTrackMoonActivityRewardAll.GetConfigList(true) ?? new List<TrackMoonActivityReward>();
	}

	public Nullable GetActivityMoonChasingRewardConfigById(int id)
	{
		return ConfigTrackMoonActivityRewardById.GetConfig(id, true);
	}

	public static ActivityMoonChasingConfig GetOrCreateInstance()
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
		_Instance = new ActivityMoonChasingConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMoonChasingConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
