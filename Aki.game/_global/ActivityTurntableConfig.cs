using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityTurntableConfig : ConfigBase
{
	private static ActivityTurntableConfig? _Instance;

	public static ActivityTurntableConfig Instance => _Instance;

	public IReadOnlyList<TurntableAwards> GetTurntableAwardsByActivityId(int activityId)
	{
		return ConfigTurntableAwardsByActivityId.GetConfigList(activityId, true) ?? Array.Empty<TurntableAwards>();
	}

	public Nullable GetTurntableInfoByActivityId(int activityId)
	{
		return ConfigTurntableInfoById.GetConfig(activityId, true);
	}

	public IReadOnlyList<TurntableActivity> GetTurntableActivityByActivityId(int activityId)
	{
		return ConfigTurntableActivityByActivityId.GetConfigList(activityId, true) ?? Array.Empty<TurntableActivity>();
	}

	public Nullable GetTurntableTaskByTaskId(int taskId)
	{
		return ConfigTurntableTaskByTaskId.GetConfig(taskId, true);
	}

	public static ActivityTurntableConfig GetOrCreateInstance()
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
		_Instance = new ActivityTurntableConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityTurntableConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
