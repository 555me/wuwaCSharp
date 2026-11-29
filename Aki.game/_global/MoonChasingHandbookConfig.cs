using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class MoonChasingHandbookConfig : ConfigBase
{
	private static MoonChasingHandbookConfig? _Instance;

	public static MoonChasingHandbookConfig Instance => _Instance;

	public Nullable GetHandbookRewardById(int rewardId)
	{
		return ConfigTrackMoonHandbookRewardById.GetConfig(rewardId, true);
	}

	public IReadOnlyList<TrackMoonHandbookReward> GetHandbookRewardList()
	{
		return ConfigTrackMoonHandbookRewardAll.GetConfigList(true) ?? new List<TrackMoonHandbookReward>();
	}

	public static MoonChasingHandbookConfig GetOrCreateInstance()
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
		_Instance = new MoonChasingHandbookConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoonChasingHandbookConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
