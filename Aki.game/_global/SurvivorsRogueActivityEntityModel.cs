using System;
using System.Collections.Generic;
using Aki.Protocol;

public class SurvivorsRogueActivityEntityModel : SurvivorsRogueEntityModel, ISurvivorsRogueActivityEntityInfo, ISurvivorsRogueCombatInfo, ISurvivorsRogueConfigInfo
{
	private static Pool<SurvivorsRogueActivityEntityModel>? ActivityEntityPool;

	public int ConfigId { get; set; }

	public ESurvivorsRogueMonsterDeathType DeathType { get; set; }

	public int BuffRadius { get; set; }

	public int[]? BuffIds { get; set; }

	public int[]? SpawnIds { get; set; }

	public int PolluteRadius { get; set; }

	static SurvivorsRogueActivityEntityModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public new static void CreateStaticDefaultValue()
	{
		ActivityEntityPool = new Pool<SurvivorsRogueActivityEntityModel>(100, (Func<SurvivorsRogueActivityEntityModel>)(() => new SurvivorsRogueActivityEntityModel()), (Action<SurvivorsRogueActivityEntityModel>)null);
	}

	public new static void ResetStaticDefaultValue()
	{
		ActivityEntityPool = null;
	}

	public static SurvivorsRogueActivityEntityModel InitFromConfigId(int configId)
	{
		SurvivorsRogueActivityEntityModel survivorsRogueActivityEntityModel = ActivityEntityPool.Get();
		if (survivorsRogueActivityEntityModel == null)
		{
			survivorsRogueActivityEntityModel = ActivityEntityPool.Create();
		}
		if (survivorsRogueActivityEntityModel != null)
		{
			survivorsRogueActivityEntityModel.ConfigId = configId;
		}
		return survivorsRogueActivityEntityModel;
	}

	public new static ISurvivorsRogueCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		if (!componentDataMap.ContainsKey("SimpleCombatComponentPb") || !componentDataMap.ContainsKey("ActivityComponentPb"))
		{
			return null;
		}
		if (!componentDataMap.TryGetValue("ActivityComponentPb", out EntityComponentPb value) || ((value != null) ? value.ActivityComponentPb : null) == null)
		{
			return null;
		}
		SurvivorsRogueActivityEntityModel survivorsRogueActivityEntityModel = ActivityEntityPool.Get();
		if (survivorsRogueActivityEntityModel == null)
		{
			survivorsRogueActivityEntityModel = ActivityEntityPool.Create();
		}
		survivorsRogueActivityEntityModel?.InitFromProto(entityData, componentDataMap);
		return survivorsRogueActivityEntityModel;
	}

	public new static void Clear()
	{
		ActivityEntityPool.Clear();
	}

	protected override void InitFromProto(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		base.InitFromProto(entityData, componentDataMap);
		ActivityComponentPb activityComponentPb = componentDataMap["ActivityComponentPb"].ActivityComponentPb;
		ConfigId = activityComponentPb.ConfigId;
		if (activityComponentPb.SurvivorsMonsterPbData != null)
		{
			EntityType = ESurvivorsRogueEntityType.Monster;
			DeathType = ESurvivorsRogueMonsterDeathType.Normal;
			BuffRadius = 0;
			BuffIds = null;
			SpawnIds = null;
			PolluteRadius = 0;
		}
		else if (activityComponentPb.SurvivorsPlayerCharacterPbData != null)
		{
			EntityType = ESurvivorsRogueEntityType.PlayerCharacter;
		}
		else if (activityComponentPb.SurvivorsWeaponPbData != null)
		{
			EntityType = ESurvivorsRogueEntityType.Weapon;
		}
		else if (activityComponentPb.SurvivorsGoldenCoinPbData != null)
		{
			EntityType = ESurvivorsRogueEntityType.GoldenCoin;
		}
	}

	public override void Update(ISurvivorsRogueCombatInfo other)
	{
		base.Update(other);
		ISurvivorsRogueActivityEntityInfo survivorsRogueActivityEntityInfo = (ISurvivorsRogueActivityEntityInfo)other;
		ConfigId = survivorsRogueActivityEntityInfo.ConfigId;
		DeathType = survivorsRogueActivityEntityInfo.DeathType;
		BuffRadius = survivorsRogueActivityEntityInfo.BuffRadius;
		BuffIds = survivorsRogueActivityEntityInfo.BuffIds;
		SpawnIds = survivorsRogueActivityEntityInfo.SpawnIds;
		PolluteRadius = survivorsRogueActivityEntityInfo.PolluteRadius;
	}

	public new virtual void Reset()
	{
		base.Reset();
		ConfigId = 0;
		DeathType = ESurvivorsRogueMonsterDeathType.Normal;
		BuffRadius = 0;
		BuffIds = null;
		SpawnIds = null;
		PolluteRadius = 0;
	}

	public new virtual void Release()
	{
		Reset();
		ActivityEntityPool.Put(this);
	}

	public new ISurvivorsRogueCombatInfo Clone()
	{
		SurvivorsRogueActivityEntityModel survivorsRogueActivityEntityModel = ActivityEntityPool.Get();
		if (survivorsRogueActivityEntityModel == null)
		{
			survivorsRogueActivityEntityModel = ActivityEntityPool.Create();
		}
		survivorsRogueActivityEntityModel?.Update(this);
		return survivorsRogueActivityEntityModel;
	}
}
