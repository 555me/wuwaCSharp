using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

[Config(0)]
public class ActivityArchipelagoConfig : ConfigBase
{
	private static ActivityArchipelagoConfig? _Instance;

	public static ActivityArchipelagoConfig Instance => _Instance;

	public Nullable GetActivityConfig(int activityId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigArchipelagoConfigByActivityId.GetConfig(activityId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public Nullable GetLevelExpConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigArchipelagoLevelExpById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<ArchipelagoLevelExp> GetAllLevelExpConfig(int activityId)
	{
		return ConfigArchipelagoLevelExpByActivityId.GetConfigList(activityId, true) ?? new List<ArchipelagoLevelExp>();
	}

	public Nullable GetArchipelagoTaskConfig(int taskId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigArchipelagoTaskByTaskId.GetConfig(taskId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<ArchipelagoTask> GetAllArchipelagoTaskConfig(int activityId)
	{
		return ConfigArchipelagoTaskByActivityId.GetConfigList(activityId, true) ?? new List<ArchipelagoTask>();
	}

	public Nullable GetAreaConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigArchipelagoAreaById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<ArchipelagoArea> GetAllAreaConfig(int activityId)
	{
		return ConfigArchipelagoAreaByActivityId.GetConfigList(activityId, true) ?? new List<ArchipelagoArea>();
	}

	public Nullable GetPhantomConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigArchipelagoPhantomGainById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<ArchipelagoPhantomGain> GetAllPhantomConfig(int activityId)
	{
		return ConfigArchipelagoPhantomGainByActivityId.GetConfigList(activityId, true) ?? new List<ArchipelagoPhantomGain>();
	}

	public IReadOnlyList<ArchipelagoChallenge> GetAllMotorChallengeConfig()
	{
		return ConfigArchipelagoChallengeAll.GetConfigList(true) ?? new List<ArchipelagoChallenge>();
	}

	public Nullable GetMotorChallengeConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigArchipelagoChallengeById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public static ActivityArchipelagoConfig GetOrCreateInstance()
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
		_Instance = new ActivityArchipelagoConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityArchipelagoConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
