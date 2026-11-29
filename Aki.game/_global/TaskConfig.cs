using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class TaskConfig : ConfigBase
{
	private static TaskConfig? _Instance;

	public static TaskConfig Instance => _Instance;

	public IReadOnlyList<MainLine> GetAllMainLineTask()
	{
		return ConfigMainLineAll.GetConfigList(true);
	}

	public Nullable GetMainLineTaskById(int taskId)
	{
		return ConfigMainLineById.GetConfig(taskId, true);
	}

	public IReadOnlyList<BranchLine> GetAllBranchLineTask()
	{
		return ConfigBranchLineAll.GetConfigList(true);
	}

	public Nullable GetBranchLineTaskById(int taskId)
	{
		return ConfigBranchLineById.GetConfig(taskId, true);
	}

	public Nullable GetBranchLineTaskByRealTaskId(int taskId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<BranchLine> allBranchLineTask = GetAllBranchLineTask();
		for (int i = 0; i < allBranchLineTask.Count; i++)
		{
			BranchLine value = allBranchLineTask[i];
			if (value.TaskId == taskId)
			{
				return value;
			}
		}
		return null;
	}

	public static TaskConfig GetOrCreateInstance()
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
		_Instance = new TaskConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TaskConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
