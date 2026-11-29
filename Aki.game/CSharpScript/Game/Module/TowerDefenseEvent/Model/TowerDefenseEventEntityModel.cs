using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public class TowerDefenseEventEntityModel : ITowerDefenseEventCombatInfo, ITowerDefenseEventEntityBaseModel
{
	public const int ENTITY_POOL_SIZE = 100;

	[StaticVariableRuleIgnore]
	private static readonly Pool<TowerDefenseEventEntityModel> EntityPool = new Pool<TowerDefenseEventEntityModel>(100, (Func<TowerDefenseEventEntityModel>)(() => new TowerDefenseEventEntityModel()), (Action<TowerDefenseEventEntityModel>)null);

	public long Uid { get; set; }

	public long OwnerId { get; set; }

	public int TemplateId { get; set; }

	public int CombatId { get; set; }

	public int SubTypeId { get; set; }

	public string? PrefabPath { get; set; }

	public string? AssetPath { get; set; }

	public int PropertyId { get; set; }

	public int? SplineId { get; set; }

	public Dictionary<int, int>? BuffIdLayers { get; set; }

	public Vector Position { get; set; } = Vector.Create(0.0, 0.0, 0.0);

	public Rotator Rotation { get; set; } = Rotator.Create(0f, 0f, 0f);

	public Dictionary<ETowerDefenseEventCombatExtraInfoType, CombatExtraInfoBase>? ExtraInfo { get; set; }

	public static ITowerDefenseEventCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		if (!componentDataMap.ContainsKey("SimpleCombatComponentPb"))
		{
			return null;
		}
		TowerDefenseEventEntityModel towerDefenseEventEntityModel = EntityPool.Get() ?? EntityPool.Create();
		towerDefenseEventEntityModel.InitFromProto(entityData, componentDataMap);
		return towerDefenseEventEntityModel;
	}

	public static void Clear()
	{
		EntityPool.Clear();
	}

	protected virtual void InitFromProto(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		SimpleCombatComponentPb simpleCombatComponentPb = componentDataMap["SimpleCombatComponentPb"].SimpleCombatComponentPb;
		Uid = entityData.Id;
		OwnerId = entityData.OwnerIncId;
		TemplateId = entityData.ConfigId;
		CombatId = 0;
		SubTypeId = simpleCombatComponentPb.SubTypeId;
		PrefabPath = null;
		AssetPath = null;
		PropertyId = 0;
		BuffIdLayers = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> buffLayer in simpleCombatComponentPb.BuffLayers)
		{
			BuffIdLayers[buffLayer.Key] = buffLayer.Value;
		}
		if (simpleCombatComponentPb.SplineMoveType != null)
		{
			SplineId = simpleCombatComponentPb.SplineMoveType.ConfigId;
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

	public virtual void Update(ITowerDefenseEventCombatInfo other)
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
		Position.Set(other.Position.X, other.Position.Y, other.Position.Z);
		Rotation.Set(other.Rotation.Pitch, other.Rotation.Yaw, other.Rotation.Roll);
	}

	public virtual bool IsValid()
	{
		return Uid > 0;
	}

	public virtual void Reset()
	{
		Uid = 0L;
		OwnerId = 0L;
		TemplateId = 0;
		CombatId = 0;
		SubTypeId = 0;
		PrefabPath = null;
		AssetPath = null;
		PropertyId = 0;
		SplineId = null;
		BuffIdLayers = null;
		Position.Set(0.0, 0.0, 0.0);
		Rotation.Set(0f, 0f, 0f);
	}

	public virtual void Release()
	{
		Reset();
		EntityPool.Put(this);
	}

	public ITowerDefenseEventCombatInfo Clone()
	{
		TowerDefenseEventEntityModel towerDefenseEventEntityModel = EntityPool.Get() ?? EntityPool.Create();
		towerDefenseEventEntityModel.Update(this);
		return towerDefenseEventEntityModel;
	}
}
