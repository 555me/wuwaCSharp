using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class FinalBattleEntityModel : IFinalBattleActivityEntityInfo, IFinalBattleCombatInfo, IStaticVariableResetter
{
	private static Pool<FinalBattleEntityModel>? EntityPool;

	public EFinalBattleEntityType EntityType { get; set; } = EFinalBattleEntityType.Monster;

	public int Uid { get; set; }

	public int OwnerId { get; set; }

	public int TemplateId { get; set; }

	public int CombatId { get; set; }

	public int SubTypeId { get; set; }

	public string? PrefabPath { get; set; }

	public string? AssetPath { get; set; }

	public int PropertyId { get; set; }

	public int? SplineId { get; set; }

	public Dictionary<int, int>? BuffIdLayers { get; set; }

	public Dictionary<int, int>? AttributeMap { get; set; }

	public Vector Position { get; set; }

	public Rotator Rotation { get; set; }

	public int ConfigId { get; set; }

	public FinalBattleEntityModel()
	{
		Position = Vector.Create(0.0, 0.0, 0.0);
		Rotation = Rotator.Create(0f, 0f, 0f);
	}

	static FinalBattleEntityModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		EntityPool = new Pool<FinalBattleEntityModel>(100, (Func<FinalBattleEntityModel>)(() => new FinalBattleEntityModel()), (Action<FinalBattleEntityModel>)null);
	}

	public static void ResetStaticDefaultValue()
	{
		EntityPool = null;
	}

	public static IFinalBattleCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		if (!componentDataMap.ContainsKey("SimpleCombatComponentPb"))
		{
			return null;
		}
		FinalBattleEntityModel finalBattleEntityModel = EntityPool.Get();
		if (finalBattleEntityModel == null)
		{
			finalBattleEntityModel = EntityPool.Create();
		}
		finalBattleEntityModel.InitFromProto(entityData, componentDataMap);
		return finalBattleEntityModel;
	}

	public static void Clear()
	{
		EntityPool.Clear();
	}

	protected void InitFromProto(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		SimpleCombatComponentPb simpleCombatComponentPb = componentDataMap["SimpleCombatComponentPb"].SimpleCombatComponentPb;
		GpuEntityComponentPb val = (componentDataMap.TryGetValue("GpuEntityComponentPb", out EntityComponentPb value) ? value.GpuEntityComponentPb : null);
		EntityType = EFinalBattleEntityType.Monster;
		Uid = (int)MathUtils.Instance.LongToNumber(entityData.Id);
		OwnerId = (int)MathUtils.Instance.LongToNumber(entityData.OwnerIncId);
		TemplateId = entityData.ConfigId;
		CombatId = 0;
		SubTypeId = simpleCombatComponentPb.SubTypeId;
		PrefabPath = null;
		AssetPath = null;
		PropertyId = 0;
		SplineId = ((simpleCombatComponentPb.SplineConfigId != 0) ? new int?(simpleCombatComponentPb.SplineConfigId) : ((int?)null));
		BuffIdLayers = ((simpleCombatComponentPb.BuffLayers != null) ? new Dictionary<int, int>((IDictionary<int, int>)simpleCombatComponentPb.BuffLayers) : null);
		AttributeMap = ((simpleCombatComponentPb.AttributeMap != null) ? new Dictionary<int, int>((IDictionary<int, int>)simpleCombatComponentPb.AttributeMap) : null);
		ConfigId = ((val != null) ? val.ConfigId : 0);
		if (((val != null) ? val.GpuMonsterEntityPbData : null) != null)
		{
			EntityType = EFinalBattleEntityType.Monster;
			Nullable config = ConfigGPUMonsterById.GetConfig(ConfigId, true);
			int propertyId;
			if (!config.HasValue)
			{
				propertyId = 0;
			}
			else
			{
				GPUMonster valueOrDefault = config.GetValueOrDefault();
				propertyId = valueOrDefault.Prop;
			}
			PropertyId = propertyId;
		}
		else if (((val != null) ? val.GpuRolePbEntityData : null) != null)
		{
			EntityType = EFinalBattleEntityType.Role;
			Nullable config2 = ConfigGPURoleById.GetConfig(ConfigId, true);
			int propertyId2;
			if (!config2.HasValue)
			{
				propertyId2 = 0;
			}
			else
			{
				GPURole valueOrDefault2 = config2.GetValueOrDefault();
				propertyId2 = valueOrDefault2.Prop;
			}
			PropertyId = propertyId2;
		}
		Vector pos = entityData.Pos;
		if (pos != null)
		{
			Position.Set((double)pos.X, (double)pos.Y, (double)pos.Z);
		}
		Rotator rot = entityData.Rot;
		if (rot != null)
		{
			Rotation.Set(rot.Pitch, rot.Yaw, rot.Roll);
		}
	}

	public void Update(IFinalBattleCombatInfo other)
	{
		EntityType = other.EntityType;
		Uid = other.Uid;
		OwnerId = other.OwnerId;
		TemplateId = other.TemplateId;
		CombatId = other.CombatId;
		SubTypeId = other.SubTypeId;
		PrefabPath = other.PrefabPath;
		AssetPath = other.AssetPath;
		PropertyId = other.PropertyId;
		SplineId = other.SplineId;
		BuffIdLayers = other.BuffIdLayers;
		AttributeMap = other.AttributeMap;
		Position.Set(other.Position.X, other.Position.Y, other.Position.Z);
		Rotation.Set(other.Rotation.Pitch, other.Rotation.Yaw, other.Rotation.Roll);
		ConfigId = ((IFinalBattleActivityEntityInfo)other).ConfigId;
	}

	public bool IsValid()
	{
		return Uid > 0;
	}

	public void Reset()
	{
		EntityType = EFinalBattleEntityType.Monster;
		Uid = 0;
		OwnerId = 0;
		TemplateId = 0;
		CombatId = 0;
		SubTypeId = 0;
		PrefabPath = null;
		AssetPath = null;
		PropertyId = 0;
		SplineId = null;
		BuffIdLayers = null;
		AttributeMap = null;
		Position.Set(0.0, 0.0, 0.0);
		Rotation.Set(0f, 0f, 0f);
		ConfigId = 0;
	}

	public void Release()
	{
		Reset();
		EntityPool.Put(this);
	}

	public IFinalBattleCombatInfo Clone()
	{
		FinalBattleEntityModel finalBattleEntityModel = EntityPool.Get();
		if (finalBattleEntityModel == null)
		{
			finalBattleEntityModel = EntityPool.Create();
		}
		finalBattleEntityModel.Update(this);
		return finalBattleEntityModel;
	}
}
