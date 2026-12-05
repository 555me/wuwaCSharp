using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class DailyActivityConfig : ConfigBase
{
	private static DailyActivityConfig? _Instance;

	public static DailyActivityConfig Instance => _Instance;

	public IReadOnlyList<Liveness>? GetAllActivityGoalData()
	{
		return ConfigLivenessAll.GetConfigList(true);
	}

	public Nullable GetActivityTaskConfigById(int taskId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigLivenessTaskByTaskId.GetConfig(taskId, true).Value;
	}

	public Dictionary<int, int> GetDropShowInfo(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		DropPackage value = ConfigDropPackageById.GetConfig(id, true).Value;
		return value.DropPreview();
	}

	public static DailyActivityConfig GetOrCreateInstance()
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
		_Instance = new DailyActivityConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DailyActivityConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
