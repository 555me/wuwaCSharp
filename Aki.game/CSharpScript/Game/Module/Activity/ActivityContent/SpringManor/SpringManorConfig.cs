using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

[Config(0)]
public class SpringManorConfig : ConfigBase
{
	private static SpringManorConfig? _Instance;

	public static SpringManorConfig Instance => _Instance;

	public Nullable GetActivityConfigByActivityId(int activityId)
	{
		return ConfigSpringFestivalByActivityId.GetConfig(activityId, true);
	}

	public int GetWorldTeleportId()
	{
		return ConfigCommonParamById.GetIntConfig("Spring26WorldTeleportId").Value;
	}

	public Nullable GetMainTaskConfigById(int id)
	{
		return ConfigSpringFestivalMainTaskById.GetConfig(id, true);
	}

	public Nullable GetMainTaskConfigByQuestId(int questId)
	{
		return ConfigSpringFestivalMainTaskByQuestId.GetConfig(questId, true);
	}

	public IReadOnlyList<SpringFestivalMainTask>? GetAllMainTaskConfig()
	{
		return ConfigSpringFestivalMainTaskAll.GetConfigList(true);
	}

	public Nullable GetSubTaskConfigByQuestId(int questId)
	{
		return ConfigSpringFestivalSubTaskByQuestId.GetConfig(questId, true);
	}

	public IReadOnlyList<SpringFestivalSubTask>? GetAllSubTaskConfig()
	{
		return ConfigSpringFestivalSubTaskAll.GetConfigList(true);
	}

	public Nullable GetLevelConfigById(int id)
	{
		return ConfigAtmosphereLevelById.GetConfig(id, true);
	}

	public IReadOnlyList<AtmosphereLevel> GetLevelConfigByActivityId(int activityId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		List<AtmosphereLevel> list = new List<AtmosphereLevel>();
		IReadOnlyList<AtmosphereLevel> configList = ConfigAtmosphereLevelAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (AtmosphereLevel item in configList)
			{
				AtmosphereLevel current = item;
				if (current.ActivityId == activityId)
				{
					list.Add(current);
				}
			}
		}
		return list;
	}

	public Nullable GetSkipEntryConfigById(int id)
	{
		return ConfigSpringFestivalSkipEntryById.GetConfig(id, true);
	}

	public Nullable GetRewardTaskConfigById(int configId)
	{
		return ConfigSpringFestivalRewardById.GetConfig(configId, true);
	}

	public IReadOnlyList<SpringFestivalReward>? GetRewardTaskConfigByActivityId(int activityId)
	{
		return ConfigSpringFestivalRewardByActivityId.GetConfigList(activityId, true);
	}

	public Nullable GetRewardTabConfigById(int configId)
	{
		return ConfigSpringFestivalRewardTabById.GetConfig(configId, true);
	}

	public IReadOnlyList<SpringFestivalRewardTab>? GetRewardTabConfigByActivityId(int activityId)
	{
		return ConfigSpringFestivalRewardTabByActivityId.GetConfigList(activityId, true);
	}

	public Nullable GetScoreRewardConfigById(int configId)
	{
		return ConfigSpringFestivalScoreRewardById.GetConfig(configId, true);
	}

	public IReadOnlyList<SpringFestivalScoreReward>? GetScoreRewardConfigListByActivityId(int activityId)
	{
		return ConfigSpringFestivalScoreRewardByActivityId.GetConfigList(activityId, true);
	}

	public int GetMapIdByActivityId(int activityId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfigByActivityId = GetActivityConfigByActivityId(activityId);
		if (!activityConfigByActivityId.HasValue)
		{
			return 0;
		}
		SpringFestival value = activityConfigByActivityId.Value;
		int instanceId = value.InstanceId;
		if (instanceId == 0)
		{
			return 0;
		}
		return (InstanceDungeonConfig.Instance?.GetInstanceMapConfigId(instanceId)).GetValueOrDefault();
	}

	public IReadOnlyList<ExhibitPhantom> GetPhantomExtraConfigByBodySize(int size)
	{
		IReadOnlyList<ExhibitPhantom> configList = ConfigExhibitPhantomByBodyType.GetConfigList(size, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)59, "PhantomExtraConfig Invalid size", new ReadOnlySpan<(string, object)>(("size", (object)size)));
			return new List<ExhibitPhantom>();
		}
		return configList;
	}

	public Nullable GetFunctionConfigById(int id)
	{
		return ConfigSpringFestivalUnlockById.GetConfig(id, true);
	}

	public Nullable GetSpringManorBrochureByActivityAndType(int activityId, EBrochureType type)
	{
		return ConfigBrochureByActivityIdAndType.GetConfig(activityId, (int)type, true);
	}

	public Nullable GetSpringManorBookItemById(int id)
	{
		return ConfigBookItemById.GetConfig(id, true);
	}

	public Nullable GetSpringManorBrochureById(int id)
	{
		return ConfigBrochureById.GetConfig(id, true);
	}

	public List<TItem>? GetRewardItem(int dropId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		if (dropId == 0)
		{
			return list;
		}
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(dropId);
		object obj;
		if (!dropPackage.HasValue)
		{
			obj = null;
		}
		else
		{
			DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
			obj = valueOrDefault.DropPreview();
		}
		Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
		if (dictionary == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key = item2.Key;
			int value = item2.Value;
			TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value);
			list.Add(item);
		}
		return list;
	}

	public int GetConditionGroupQuestId(int conditionGroupId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigConditionById.GetConfig(conditionGroupId, true);
		if (config.HasValue)
		{
			Condition value = config.Value;
			value.LimitParams().TryGetValue("NewQuestId", out var value2);
			return (int)Convert.ToDouble(value2);
		}
		return 0;
	}

	public int GetConditionGroupLevelPlayId(int conditionGroupId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigConditionById.GetConfig(conditionGroupId, true);
		if (config.HasValue)
		{
			Condition value = config.Value;
			value.LimitParams().TryGetValue("LevelPlayId", out var value2);
			return (int)Convert.ToDouble(value2);
		}
		return 0;
	}

	public static SpringManorConfig GetOrCreateInstance()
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
		_Instance = new SpringManorConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SpringManorConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
