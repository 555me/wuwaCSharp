using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityBeginnerBookConfig : ConfigBase
{
	private static ActivityBeginnerBookConfig? _Instance;

	public static ActivityBeginnerBookConfig Instance => _Instance;

	public WorldNewJourney GetActivityBeginnerConfig(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigWorldNewJourneyById.GetConfig(id, true).Value;
	}

	public WorldNewJourney[] GetAllActivityBeginnerConfig()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<WorldNewJourney> configList = ConfigWorldNewJourneyAll.GetConfigList(true);
		WorldNewJourney[] array = new WorldNewJourney[configList.Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = configList[i];
		}
		return array;
	}

	public static ActivityBeginnerBookConfig GetOrCreateInstance()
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
		_Instance = new ActivityBeginnerBookConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityBeginnerBookConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
