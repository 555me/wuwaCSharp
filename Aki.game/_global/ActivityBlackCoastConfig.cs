using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityBlackCoastConfig : ConfigBase
{
	private static ActivityBlackCoastConfig? _Instance;

	public static ActivityBlackCoastConfig Instance => _Instance;

	public Nullable GetActivityConfig(int activityId)
	{
		return ConfigBlackCoastThemeConfigByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetStageConfig(int stageId)
	{
		return ConfigBlackCoastThemeStageReById.GetConfig(stageId, true);
	}

	public IReadOnlyList<BlackCoastThemeStageRe> GetAllStageConfigByActivityId(int activityId)
	{
		return ConfigBlackCoastThemeStageReByActivityId.GetConfigList(activityId, true) ?? Array.Empty<BlackCoastThemeStageRe>();
	}

	public Nullable GetTaskConfig(int taskId)
	{
		return ConfigBlackCoastThemeTaskReByTaskId.GetConfig(taskId, true);
	}

	public IReadOnlyList<BlackCoastThemeTaskRe> GetAllTaskConfigByStageId(int stageId)
	{
		return ConfigBlackCoastThemeTaskReByStageId.GetConfigList(stageId, true) ?? Array.Empty<BlackCoastThemeTaskRe>();
	}

	public Nullable GetRewardConfig(int id)
	{
		return ConfigBlackCoastThemeRewardReById.GetConfig(id, true);
	}

	public IReadOnlyList<BlackCoastThemeRewardRe> GetAllRewardConfigByActivityId(int activityId)
	{
		return ConfigBlackCoastThemeRewardReByActivityId.GetConfigList(activityId, true) ?? Array.Empty<BlackCoastThemeRewardRe>();
	}

	public static ActivityBlackCoastConfig GetOrCreateInstance()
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
		_Instance = new ActivityBlackCoastConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityBlackCoastConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
