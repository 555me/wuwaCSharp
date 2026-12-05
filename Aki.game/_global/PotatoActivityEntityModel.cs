using System;
using System.Collections.Generic;
using Aki.Protocol;

public class PotatoActivityEntityModel : PotatoEntityModel, IPotatoActivityEntityInfo, IPotatoCombatInfo, IPotatoConfigInfo
{
	private static Pool<PotatoActivityEntityModel>? ActivityEntityPool;

	public int ConfigId { get; set; }

	public EPotatoMonsterDeathType DeathType { get; set; }

	public int BuffRadius { get; set; }

	public int[]? BuffIds { get; set; }

	public int[]? SpawnIds { get; set; }

	public int PolluteRadius { get; set; }

	public int IncId { get; set; }

	public int SpawnConfigId { get; set; }

	public int SpawnConfigGroupIndex { get; set; }

	static PotatoActivityEntityModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public new static void CreateStaticDefaultValue()
	{
		ActivityEntityPool = new Pool<PotatoActivityEntityModel>(100, (Func<PotatoActivityEntityModel>)(() => new PotatoActivityEntityModel()), (Action<PotatoActivityEntityModel>)null);
	}

	public new static void ResetStaticDefaultValue()
	{
		ActivityEntityPool = null;
	}

	public static PotatoActivityEntityModel InitFromConfigId(int configId)
	{
		PotatoActivityEntityModel potatoActivityEntityModel = ActivityEntityPool.Get();
		if (potatoActivityEntityModel == null)
		{
			potatoActivityEntityModel = ActivityEntityPool.Create();
		}
		if (potatoActivityEntityModel != null)
		{
			potatoActivityEntityModel.ConfigId = configId;
		}
		return potatoActivityEntityModel;
	}

	public new static IPotatoCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		if (!componentDataMap.ContainsKey("SimpleCombatComponentPb") || !componentDataMap.ContainsKey("ActivityComponentPb"))
		{
			return null;
		}
		if (!componentDataMap.TryGetValue("ActivityComponentPb", out EntityComponentPb value) || ((value != null) ? value.ActivityComponentPb : null) == null)
		{
			return null;
		}
		PotatoActivityEntityModel potatoActivityEntityModel = ActivityEntityPool.Get();
		if (potatoActivityEntityModel == null)
		{
			potatoActivityEntityModel = ActivityEntityPool.Create();
		}
		potatoActivityEntityModel?.InitFromProto(entityData, componentDataMap);
		return potatoActivityEntityModel;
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
		if (activityComponentPb.KurotatoMonsterEntityPbData != null)
		{
			EntityType = EPotatoEntityType.Monster;
			DeathType = EPotatoMonsterDeathType.Normal;
			BuffRadius = 0;
			BuffIds = null;
			SpawnIds = null;
			PolluteRadius = 0;
			SpawnConfigId = activityComponentPb.KurotatoMonsterEntityPbData.SpawnConfigId;
			SpawnConfigGroupIndex = activityComponentPb.KurotatoMonsterEntityPbData.SpawnConfigGroupIndex;
		}
		else if (activityComponentPb.KurotatoCharacterEntityPbData != null)
		{
			EntityType = EPotatoEntityType.PlayerCharacter;
		}
		else if (activityComponentPb.KurotatoWeaponEntityPbData != null)
		{
			EntityType = EPotatoEntityType.Weapon;
			IncId = activityComponentPb.KurotatoWeaponEntityPbData.IncId;
		}
		else if (activityComponentPb.KurotatoDropEntityPbData != null)
		{
			EntityType = EPotatoEntityType.GoldenCoin;
		}
		else if (activityComponentPb.KurotatoStructureEntityPbData != null)
		{
			EntityType = EPotatoEntityType.Structure;
		}
	}

	public override void Update(IPotatoCombatInfo other)
	{
		base.Update(other);
		IPotatoActivityEntityInfo potatoActivityEntityInfo = (IPotatoActivityEntityInfo)other;
		ConfigId = potatoActivityEntityInfo.ConfigId;
		DeathType = potatoActivityEntityInfo.DeathType;
		BuffRadius = potatoActivityEntityInfo.BuffRadius;
		BuffIds = potatoActivityEntityInfo.BuffIds;
		SpawnIds = potatoActivityEntityInfo.SpawnIds;
		PolluteRadius = potatoActivityEntityInfo.PolluteRadius;
		SpawnConfigId = potatoActivityEntityInfo.SpawnConfigId;
		SpawnConfigGroupIndex = potatoActivityEntityInfo.SpawnConfigGroupIndex;
	}

	public override void Reset()
	{
		base.Reset();
		ConfigId = 0;
		DeathType = EPotatoMonsterDeathType.Normal;
		BuffRadius = 0;
		BuffIds = null;
		SpawnIds = null;
		PolluteRadius = 0;
		SpawnConfigId = 0;
		SpawnConfigGroupIndex = 0;
	}

	public override void Release()
	{
		Reset();
		ActivityEntityPool.Put(this);
	}

	public override IPotatoCombatInfo Clone()
	{
		PotatoActivityEntityModel potatoActivityEntityModel = ActivityEntityPool.Get();
		if (potatoActivityEntityModel == null)
		{
			potatoActivityEntityModel = ActivityEntityPool.Create();
		}
		potatoActivityEntityModel?.Update(this);
		return potatoActivityEntityModel;
	}
}
