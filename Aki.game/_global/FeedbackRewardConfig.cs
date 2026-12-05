using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class FeedbackRewardConfig : ConfigBase
{
	private static FeedbackRewardConfig? _Instance;

	public static FeedbackRewardConfig Instance => _Instance;

	public Nullable GetGivebackScoreRewardById(int id)
	{
		return ConfigGivebackScoreRewardById.GetConfig(id, true);
	}

	public IReadOnlyList<GivebackScoreReward>? GetGivebackScoreRewardAll()
	{
		return ConfigGivebackScoreRewardAll.GetConfigList(true);
	}

	public Nullable GetGivebackTaskById(int id)
	{
		return ConfigGivebackTaskByTaskId.GetConfig(id, true);
	}

	public IReadOnlyList<GivebackTask>? GetGivebackTaskAll()
	{
		return ConfigGivebackTaskAll.GetConfigList(true);
	}

	public static FeedbackRewardConfig GetOrCreateInstance()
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
		_Instance = new FeedbackRewardConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FeedbackRewardConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
