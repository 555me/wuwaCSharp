using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class MoonChasingRewardConfig : ConfigBase
{
	private static MoonChasingRewardConfig? _Instance;

	public static MoonChasingRewardConfig Instance => _Instance;

	public IReadOnlyList<TrackMoonTargetType> GetAllRewardTargetTypeList()
	{
		return ConfigTrackMoonTargetTypeAll.GetConfigList(true);
	}

	public TrackMoonTarget GetRewardTargetById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigTrackMoonTargetById.GetConfig(id, true).Value;
	}

	public static MoonChasingRewardConfig GetOrCreateInstance()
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
		_Instance = new MoonChasingRewardConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoonChasingRewardConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
