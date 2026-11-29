using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;

[Config(0)]
public class ActivityRoadBookConfig : ConfigBase
{
	private static ActivityRoadBookConfig? _Instance;

	public static ActivityRoadBookConfig Instance => _Instance;

	public Nullable GetActivityConfig(int activityId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoadBookConfigByActivityId.GetConfig(activityId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public Nullable GetLevelExpConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoadBookLevelExpById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<RoadBookLevelExp> GetAllLevelExpConfig(int activityId)
	{
		return ConfigRoadBookLevelExpByActivityId.GetConfigList(activityId, true) ?? new List<RoadBookLevelExp>();
	}

	public Nullable GetRoadBookTaskConfig(int taskId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoadBookTaskByTaskId.GetConfig(taskId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<RoadBookTask> GetAllRoadBookTaskConfig(int activityId)
	{
		return ConfigRoadBookTaskByActivityId.GetConfigList(activityId, true) ?? new List<RoadBookTask>();
	}

	public Nullable GetAreaConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoadBookAreaById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<RoadBookArea> GetAllAreaConfig(int activityId)
	{
		return ConfigRoadBookAreaByActivityId.GetConfigList(activityId, true) ?? new List<RoadBookArea>();
	}

	public Nullable GetPhantomConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoadBookPhantomGainById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<RoadBookPhantomGain> GetAllPhantomConfig(int activityId)
	{
		return ConfigRoadBookPhantomGainByActivityId.GetConfigList(activityId, true) ?? new List<RoadBookPhantomGain>();
	}

	public IReadOnlyList<MotorcycleChallenge> GetAllMotorChallengeConfig()
	{
		return ConfigMotorcycleChallengeAll.GetConfigList(true) ?? new List<MotorcycleChallenge>();
	}

	public Nullable GetMotorChallengeConfig(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigMotorcycleChallengeById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public static ActivityRoadBookConfig GetOrCreateInstance()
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
		_Instance = new ActivityRoadBookConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityRoadBookConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
