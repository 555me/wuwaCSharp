using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityMapTravelConfig : ConfigBase
{
	private static ActivityMapTravelConfig? _Instance;

	public static ActivityMapTravelConfig Instance => _Instance;

	public Nullable GetActivityConfig(int activityId)
	{
		return ConfigMapTravelConfigByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetLevelExpConfig(int id)
	{
		return ConfigMapLevelExpById.GetConfig(id, true);
	}

	public IReadOnlyList<MapLevelExp> GetAllLevelExpConfig(int activityId)
	{
		return ConfigMapLevelExpByActivityId.GetConfigList(activityId, true) ?? new MapLevelExp[0];
	}

	public Nullable GetTravelTaskConfig(int taskId)
	{
		return ConfigTravelTaskByTaskId.GetConfig(taskId, true);
	}

	public IReadOnlyList<TravelTask> GetAllTravelTaskConfig(int activityId)
	{
		return ConfigTravelTaskByActivityId.GetConfigList(activityId, true) ?? new TravelTask[0];
	}

	public Nullable GetAreaConfig(int id)
	{
		return ConfigTravelTaskAreaById.GetConfig(id, true);
	}

	public IReadOnlyList<TravelTaskArea> GetAllAreaConfig(int activityId)
	{
		return ConfigTravelTaskAreaByActivityId.GetConfigList(activityId, true) ?? new TravelTaskArea[0];
	}

	public Nullable GetQuestConfig(int id)
	{
		return ConfigTravelPhantomQuestById.GetConfig(id, true);
	}

	public Nullable GetQuestConfigByMapMarkId(int markId)
	{
		return ConfigTravelPhantomQuestByMapMarkId.GetConfig(markId, true);
	}

	public IReadOnlyList<TravelPhantomQuest> GetAllQuestConfig(int activityId)
	{
		return ConfigTravelPhantomQuestByActivityId.GetConfigList(activityId, true) ?? new TravelPhantomQuest[0];
	}

	public Nullable GetPhantomConfig(int id)
	{
		return ConfigPhantomGainById.GetConfig(id, true);
	}

	public IReadOnlyList<PhantomGain> GetAllPhantomConfig(int activityId)
	{
		return ConfigPhantomGainByActivityId.GetConfigList(activityId, true) ?? new PhantomGain[0];
	}

	public IReadOnlyList<SoarChallenge> GetAllSoarChallengeConfig()
	{
		return ConfigSoarChallengeAll.GetConfigList(true) ?? new SoarChallenge[0];
	}

	public Nullable GetSoarChallengeConfig(int id)
	{
		return ConfigSoarChallengeById.GetConfig(id, true);
	}

	public static ActivityMapTravelConfig GetOrCreateInstance()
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
		_Instance = new ActivityMapTravelConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityMapTravelConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
