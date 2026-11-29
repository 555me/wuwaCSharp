using System;
using System.Collections.Generic;
using Aki.Protocol;

public class PinballBattleEntityModel : PinballBattleEntityBaseModel, IPinballBattleCombatInfo, IStaticVariableResetter
{
	private static Pool<PinballBattleEntityModel>? EntityPool;

	public EPinballBattleEntityType EntityType { get; set; }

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

	public PinballBattleEntityModel()
	{
		Position = Vector.Create(0.0, 0.0, 0.0);
		Rotation = Rotator.Create(0f, 0f, 0f);
	}

	static PinballBattleEntityModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		EntityPool = new Pool<PinballBattleEntityModel>(100, (Func<PinballBattleEntityModel>)(() => new PinballBattleEntityModel()), (Action<PinballBattleEntityModel>)null);
	}

	public static void ResetStaticDefaultValue()
	{
		EntityPool = null;
	}

	public new static IPinballBattleCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		if (!componentDataMap.ContainsKey("SimpleCombatComponentPb"))
		{
			return null;
		}
		PinballBattleEntityModel pinballBattleEntityModel = EntityPool.Get();
		if (pinballBattleEntityModel == null)
		{
			pinballBattleEntityModel = EntityPool.Create();
		}
		pinballBattleEntityModel?.InitFromProto(entityData, componentDataMap);
		return pinballBattleEntityModel;
	}

	public new static void Clear()
	{
		EntityPool.Clear();
	}

	protected virtual void InitFromProto(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		SimpleCombatComponentPb simpleCombatComponentPb = componentDataMap["SimpleCombatComponentPb"].SimpleCombatComponentPb;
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
		Vector pos = entityData.Pos;
		if (pos != null)
		{
			Position.Set((double)(0f - pos.X), (double)pos.Y, (double)pos.Z);
		}
		Rotator rot = entityData.Rot;
		if (rot != null)
		{
			Rotation.Set(rot.Pitch, rot.Yaw, rot.Roll);
		}
	}

	public virtual void Update(IPinballBattleCombatInfo other)
	{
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
	}

	public bool IsValid()
	{
		return Uid > 0;
	}

	public virtual void Reset()
	{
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
	}

	public virtual void Release()
	{
		Reset();
		EntityPool.Put(this);
	}

	public virtual IPinballBattleCombatInfo Clone()
	{
		PinballBattleEntityModel pinballBattleEntityModel = EntityPool.Get();
		if (pinballBattleEntityModel == null)
		{
			pinballBattleEntityModel = EntityPool.Create();
		}
		pinballBattleEntityModel?.Update(this);
		return pinballBattleEntityModel;
	}
}
