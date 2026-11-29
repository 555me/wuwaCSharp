using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class AvignonConfig : ConfigBase
{
	private static AvignonConfig? _Instance;

	public static AvignonConfig Instance => _Instance;

	public IReadOnlyList<AvignonStage> GetStageConfigAll()
	{
		return ConfigAvignonStageAll.GetConfigList(true) ?? new AvignonStage[0];
	}

	public Nullable GetStageConfigById(int stageId)
	{
		return ConfigAvignonStageById.GetConfig(stageId, true);
	}

	public IReadOnlyList<AvignonTask> GetAvignonTaskConfigByStageId(int stageId)
	{
		return ConfigAvignonTaskByStageId.GetConfigList(stageId, true);
	}

	public Nullable GetAvignonTaskConfigByTaskId(int taskId)
	{
		return ConfigAvignonTaskByTaskId.GetConfig(taskId, true);
	}

	public static AvignonConfig GetOrCreateInstance()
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
		_Instance = new AvignonConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AvignonConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
