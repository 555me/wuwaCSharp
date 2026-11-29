using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ActivityPrizeDrawingConfig : ConfigBase
{
	private static ActivityPrizeDrawingConfig? _Instance;

	public static ActivityPrizeDrawingConfig Instance => _Instance;

	public Nullable GetKujiActivityByActivityId(int activityId)
	{
		return ConfigKujiActivityByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetKujiAwardsGroupById(int id)
	{
		return ConfigKujiAwardsGroupById.GetConfig(id, true);
	}

	public IReadOnlyList<KujiAwardsGroup>? GetKujiAwardsGroupByKujiId(int kujiId)
	{
		return ConfigKujiAwardsGroupByKujiId.GetConfigList(kujiId, true);
	}

	public Nullable GetKujiQuestConfigById(int id)
	{
		return ConfigKujiQuestById.GetConfig(id, true);
	}

	public IReadOnlyList<KujiQuest>? GetKujiQuestConfigByKujiId(int kujiId)
	{
		return ConfigKujiQuestByKujiId.GetConfigList(kujiId, true);
	}

	public static ActivityPrizeDrawingConfig GetOrCreateInstance()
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
		_Instance = new ActivityPrizeDrawingConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityPrizeDrawingConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
