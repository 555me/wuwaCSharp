using System;
using Aki.Config;

[Config(0)]
public class ActivityDailyAdventureConfig : ConfigBase
{
	private static ActivityDailyAdventureConfig? _Instance;

	public static ActivityDailyAdventureConfig Instance => _Instance;

	public Nullable GetActivityDailyAdventureConfig(int activityId)
	{
		return ConfigDailyAdventureActivityByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetDailyAdventureTaskConfig(int taskId)
	{
		return ConfigDailyAdventureTaskByTaskId.GetConfig(taskId, true);
	}

	public Nullable GetDailyAdventurePointConfig(int id)
	{
		return ConfigDailyAdventurePointById.GetConfig(id, true);
	}

	public static ActivityDailyAdventureConfig GetOrCreateInstance()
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
		_Instance = new ActivityDailyAdventureConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityDailyAdventureConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
