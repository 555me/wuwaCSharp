using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

[Config(0)]
public class FishingConfig : ConfigBase
{
	private static FishingConfig? _Instance;

	public static FishingConfig Instance => _Instance;

	public Nullable GetFishingItemConfig(int itemId)
	{
		return ConfigFishingItemById.GetConfig(itemId, true);
	}

	public IReadOnlyList<FishingItem> GetAllFishingItemConfig()
	{
		return ConfigFishingItemAll.GetConfigList(true);
	}

	public Nullable GetFishingTagConfig(int id)
	{
		return ConfigFishingTagById.GetConfig(id, true);
	}

	public Nullable GetFishingQteConfig(int gameplayId)
	{
		return ConfigFishingQteConfigById.GetConfig(gameplayId, true);
	}

	public Nullable GetFishingPointConfigById(int id)
	{
		return ConfigFishingPointById.GetConfig(id, true);
	}

	public Nullable GetFishingPointConfigByEntityId(int entityId)
	{
		return ConfigFishingPointByEntityConfigId.GetConfig(entityId, true);
	}

	public FishingGridItemShape GetFishingShapeConfig(int shapeId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingGridItemShapeById.GetConfig(shapeId, true).Value;
	}

	public FishingPort GetFishingPortConfig(int portId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingPortById.GetConfig(portId, true).Value;
	}

	public FishingShipSkin GetFishingShipSkinConfig(int skinId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingShipSkinById.GetConfig(skinId, true).Value;
	}

	public IReadOnlyList<FishingShipSkin> GetAllFishingSkinConfig()
	{
		return ConfigFishingShipSkinAll.GetConfigList(true);
	}

	public int GetFishingQualityRatioByQualityId(int id)
	{
		return ConfigCommonParamById.GetIntArrayConfig("FishingPriceQualityRatioNew")[id - 1];
	}

	public IReadOnlyList<FishingReputation> GetAllFishingReputation()
	{
		return ConfigFishingReputationAll.GetConfigList(true);
	}

	public FishingReputation GetFishingReputationByLevel(int level)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingReputationByLevel.GetConfig(level, true).Value;
	}

	public FishingQuality GetFishingQualityConfig(int qualityId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingQualityById.GetConfig(qualityId, true).Value;
	}

	public Nullable GetFishingEntrust(int id)
	{
		return ConfigFishingEntrustById.GetConfig(id, true);
	}

	public FishingPosition GetFishingPortPosition(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingPositionById.GetConfig(id, true).Value;
	}

	public FishingDelivery GetFishingDelivery(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingDeliveryById.GetConfig(id, true).Value;
	}

	public FishingTech GetFishingTechById(int techId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingTechById.GetConfig(techId, true).Value;
	}

	public FishingTechEffect GetFishingTechEffectById(int techEffectId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingTechEffectById.GetConfig(techEffectId, true).Value;
	}

	public IReadOnlyList<FishingTechEffect> GetFishingTechEffectByType(int techEffectType)
	{
		return ConfigFishingTechEffectByType.GetConfigList(techEffectType, true);
	}

	public IReadOnlyList<FishingTech> GetFishingTechList()
	{
		return ConfigFishingTechAll.GetConfigList(true);
	}

	public FishingNpcPerform GetFishingNpcPerform(string id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingNpcPerformById.GetConfig(id, true).Value;
	}

	public FishingEntrustPool GetFishingEntrustPoolById(int poolId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingEntrustPoolById.GetConfig(poolId, true).Value;
	}

	public IReadOnlyList<FishingEntrustPool> GetAllFishingEntrustPool()
	{
		return ConfigFishingEntrustPoolAll.GetConfigList(true);
	}

	public FishingEntrustType GetFishingEntrustType(int type)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingEntrustTypeById.GetConfig(type, true).Value;
	}

	public FishingManualRefresh GetFishingManualRefreshById(int refreshId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingManualRefreshById.GetConfig(refreshId, true).Value;
	}

	public IReadOnlyList<FishingManualRefresh> GetFishingManualRefreshByEntrustPoolTypeAndStar(int poolType, int star)
	{
		return ConfigFishingManualRefreshByEntrustPoolTypeAndStar.GetConfigList(poolType, star, true);
	}

	public IReadOnlyList<FishingPoint> GetFishingPointByShowItem(int itemId)
	{
		return ConfigFishingPointByShowItem.GetConfigList(itemId, true);
	}

	public Nullable GetFishingActivityConfig(int activityId)
	{
		return ConfigFishingActivityByActivityId.GetConfig(activityId, true);
	}

	public Nullable GetFishingActivityGroupConfig(int groupId)
	{
		return ConfigFishingActivityGroupById.GetConfig(groupId, true);
	}

	public IReadOnlyList<FishingActivityGroup> GetAllFishingActivityGroupConfig()
	{
		return ConfigFishingActivityGroupAll.GetConfigList(true) ?? Array.Empty<FishingActivityGroup>();
	}

	public Nullable GetFishingActivityLimitTask(int taskId)
	{
		return ConfigFishingActivityLimitTaskByTaskId.GetConfig(taskId, true);
	}

	public Nullable GetFishingActivityMilestone(int id)
	{
		return ConfigFishingActivityMilestoneById.GetConfig(id, true);
	}

	public IReadOnlyList<FishingActivityMilestone> GetAllFishingActivityMilestone()
	{
		return ConfigFishingActivityMilestoneAll.GetConfigList(true) ?? Array.Empty<FishingActivityMilestone>();
	}

	public FishingIllustratedReward GetFishingIllustratedRewardById(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingIllustratedRewardById.GetConfig(id, true).Value;
	}

	public FishingNotice GetFishingNotice(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigFishingNoticeById.GetConfig(id, true).Value;
	}

	public static FishingConfig GetOrCreateInstance()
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
		_Instance = new FishingConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FishingConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
