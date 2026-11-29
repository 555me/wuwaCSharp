using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class BeginnerCarnivalConfig : ConfigBase
{
	private static BeginnerCarnivalConfig? _Instance;

	public static BeginnerCarnivalConfig Instance => _Instance;

	public Nullable GetNewbieCarnivalTask(int taskId)
	{
		return ConfigNewbieCarnivalTaskByTaskId.GetConfig(taskId, true);
	}

	public Nullable GetNewbieCarnivalTaskType(int typeId)
	{
		return ConfigNewbieCarnivalTaskTypeById.GetConfig(typeId, true);
	}

	public Nullable GetNewbieCarnivalParam(int activityId)
	{
		return ConfigNewbieCarnivalParamByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetNewbieCarnivalRole(int roleId)
	{
		return ConfigNewbieCarnivalRoleByRoleId.GetConfig(roleId, true);
	}

	public Nullable GetNewbieCarnivalTaskByTaskType(int taskType)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewbieCarnivalTask> configList = ConfigNewbieCarnivalTaskByTaskType.GetConfigList(taskType, true);
		if (configList == null || configList.Count == 0)
		{
			return null;
		}
		return configList[0];
	}

	public static BeginnerCarnivalConfig GetOrCreateInstance()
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
		_Instance = new BeginnerCarnivalConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BeginnerCarnivalConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
