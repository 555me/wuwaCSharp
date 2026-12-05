using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityScratchTicketConfig : ConfigBase
{
	private static ActivityScratchTicketConfig? _Instance;

	public static ActivityScratchTicketConfig Instance => _Instance;

	public Nullable GetScratchTicketConfig(int activityId)
	{
		Nullable config = ConfigScratchCardActivityReById.GetConfig(activityId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)244, (ELogAuthor)59, "ScratchCardActivityRe读表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
		}
		return config;
	}

	public Nullable GetScratchTicketRoundConfig(int id)
	{
		Nullable config = ConfigScratchCardRoundReByRoundId.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)244, (ELogAuthor)59, "ScratchCardRoundRe读表失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetScratchTicketRewardConfig(int id)
	{
		Nullable config = ConfigScratchCardRewardReById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)244, (ELogAuthor)59, "ScratchCardRewardRe读表失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<ScratchCardRewardRe>? GetScratchTicketRewardConfigList(int roundId)
	{
		IReadOnlyList<ScratchCardRewardRe> configList = ConfigScratchCardRewardReByType.GetConfigList(roundId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)244, (ELogAuthor)59, "ScratchCardRewardRe读表失败", new ReadOnlySpan<(string, object)>(("roundId", (object)roundId)));
		}
		return configList;
	}

	public Nullable GetScratchTicketConditionConfig(int id)
	{
		Nullable config = ConfigScratchCardTimesReByTaskId.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)244, (ELogAuthor)59, "ScratchCardTimesRe读表失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public static ActivityScratchTicketConfig GetOrCreateInstance()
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
		_Instance = new ActivityScratchTicketConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityScratchTicketConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
