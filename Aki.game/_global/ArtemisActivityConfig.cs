using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ArtemisActivityConfig : ConfigBase
{
	private static ArtemisActivityConfig? _Instance;

	public static ArtemisActivityConfig Instance => _Instance;

	public Nullable GetArtemisByActivityIdAndDay(int id, int day)
	{
		return ConfigArtemisByDay.GetConfig(id, day, true);
	}

	public IReadOnlyList<Artemis>? GetArtemisGroupByActivityId(int activityId)
	{
		return ConfigArtemisByActivityId.GetConfigList(activityId, true);
	}

	public Nullable GetArtemisChatConfigById(int id)
	{
		return ConfigArtemisChatById.GetConfig(id, true);
	}

	public Nullable GetArtemisQteConfigById(int id)
	{
		return ConfigArtemisQteById.GetConfig(id, true);
	}

	public static ArtemisActivityConfig GetOrCreateInstance()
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
		_Instance = new ArtemisActivityConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ArtemisActivityConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
