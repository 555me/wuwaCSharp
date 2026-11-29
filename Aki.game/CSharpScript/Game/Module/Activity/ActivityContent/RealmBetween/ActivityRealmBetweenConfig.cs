using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

[Config(0)]
public class ActivityRealmBetweenConfig : ConfigBase
{
	private static ActivityRealmBetweenConfig? _Instance;

	public static ActivityRealmBetweenConfig Instance => _Instance;

	public Nullable GetActivityConfig(int activityId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRealmBetweenConfigByActivityId.GetConfig(activityId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public Nullable GetLevelExpConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRealmBetweenLevelExpById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<RealmBetweenLevelExp> GetAllLevelExpConfig(int activityId)
	{
		return ConfigRealmBetweenLevelExpByActivityId.GetConfigList(activityId, true) ?? new List<RealmBetweenLevelExp>();
	}

	public Nullable GetRealmBetweenTaskConfig(int taskId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRealmBetweenTaskByTaskId.GetConfig(taskId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<RealmBetweenTask> GetAllRealmBetweenTaskConfig(int activityId)
	{
		return ConfigRealmBetweenTaskByActivityId.GetConfigList(activityId, true) ?? new List<RealmBetweenTask>();
	}

	public Nullable GetAreaConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRealmBetweenAreaById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<RealmBetweenArea> GetAllAreaConfig(int activityId)
	{
		return ConfigRealmBetweenAreaByActivityId.GetConfigList(activityId, true) ?? new List<RealmBetweenArea>();
	}

	public Nullable GetPhantomConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRealmBetweenPhantomGainById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<RealmBetweenPhantomGain> GetAllPhantomConfig(int activityId)
	{
		return ConfigRealmBetweenPhantomGainByActivityId.GetConfigList(activityId, true) ?? new List<RealmBetweenPhantomGain>();
	}

	public IReadOnlyList<RealmBetweenChallenge> GetAllMotorChallengeConfig()
	{
		return ConfigRealmBetweenChallengeAll.GetConfigList(true) ?? new List<RealmBetweenChallenge>();
	}

	public Nullable GetMotorChallengeConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRealmBetweenChallengeById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public static ActivityRealmBetweenConfig GetOrCreateInstance()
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
		_Instance = new ActivityRealmBetweenConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRealmBetweenConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
