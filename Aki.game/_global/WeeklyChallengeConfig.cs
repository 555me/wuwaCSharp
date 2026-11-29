using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class WeeklyChallengeConfig : ConfigBase
{
	private static WeeklyChallengeConfig? _Instance;

	public static WeeklyChallengeConfig Instance => _Instance;

	public Nullable GetPlayConfigById(int playId)
	{
		return ConfigWeeklyFrameHelpById.GetConfig(playId, true);
	}

	public IReadOnlyList<WeeklyFrameAward>? GetAllScoreRewardTasks()
	{
		return ConfigWeeklyFrameAwardAll.GetConfigList(true);
	}

	public Nullable GetScoreRewardTaskById(int taskId)
	{
		return ConfigWeeklyFrameAwardById.GetConfig(taskId, true);
	}

	public IReadOnlyList<ActivityTab>? GetAllActivityTabConfigs()
	{
		return ConfigActivityTabAll.GetConfigList(true);
	}

	public Nullable GetActivityTabByType(int type)
	{
		return ConfigActivityTabByType.GetConfig(type, true);
	}

	public static WeeklyChallengeConfig GetOrCreateInstance()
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
		_Instance = new WeeklyChallengeConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static WeeklyChallengeConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
