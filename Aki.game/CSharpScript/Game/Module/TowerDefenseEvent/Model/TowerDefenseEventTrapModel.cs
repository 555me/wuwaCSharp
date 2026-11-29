using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public class TowerDefenseEventTrapModel : TowerDefenseEventEntityModel, ITowerDefenseEventTrapInfo, ITowerDefenseEventTrapBaseInfo, ITowerDefenseEventCombatInfo, ITowerDefenseEventConfigInfo
{
	[StaticVariableRuleIgnore]
	private static readonly Pool<TowerDefenseEventTrapModel> TrapPool = new Pool<TowerDefenseEventTrapModel>(100, (Func<TowerDefenseEventTrapModel>)(() => new TowerDefenseEventTrapModel()), (Action<TowerDefenseEventTrapModel>)null);

	public int ConfigId { get; set; }

	public int TrapId { get; set; }

	public int Level { get; set; }

	public int BranchId { get; set; }

	public int DefaultCost { get; set; }

	public int DeconstructReturn { get; set; }

	public Vector2D GridSize { get; set; } = new Vector2D();

	public ETowerDefenseEventTrapPlacementType PlacementType { get; set; } = ETowerDefenseEventTrapPlacementType.Ground;

	public bool CanRotate { get; set; } = true;

	public string? GridId { get; set; }

	public Vector2D Coords { get; set; } = new Vector2D();

	public int Degree { get; set; }

	public new static ITowerDefenseEventCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		if (!componentDataMap.ContainsKey("SimpleCombatComponentPb") || !componentDataMap.ContainsKey("GridObjectComponentPb") || !componentDataMap.TryGetValue("TrapDefenseComponentPb", out EntityComponentPb value))
		{
			return null;
		}
		if (value.TrapDefenseComponentPb.BuildingPbData == null)
		{
			return null;
		}
		TowerDefenseEventTrapModel towerDefenseEventTrapModel = TrapPool.Get() ?? TrapPool.Create();
		towerDefenseEventTrapModel.InitFromProto(entityData, componentDataMap);
		return towerDefenseEventTrapModel;
	}

	public new static void Clear()
	{
		TrapPool.Clear();
	}

	public static TowerDefenseEventTrapModel GetTrapModel(ITowerDefenseEventTrapBaseInfo baseInfo)
	{
		TowerDefenseEventTrapModel towerDefenseEventTrapModel = TrapPool.Get() ?? TrapPool.Create();
		towerDefenseEventTrapModel.Update(baseInfo);
		return towerDefenseEventTrapModel;
	}

	protected override void InitFromProto(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		base.InitFromProto(entityData, componentDataMap);
		GridObjectComponentPb gridObjectComponentPb = componentDataMap["GridObjectComponentPb"].GridObjectComponentPb;
		GridId = gridObjectComponentPb.InitGridPlacementPbInfo.ActorGuid;
		Coords.Set((double)gridObjectComponentPb.InitGridPlacementPbInfo.X, (double)gridObjectComponentPb.InitGridPlacementPbInfo.Y);
		Degree = TowerDefenseEventUtility.ConvertDirection2Degree(gridObjectComponentPb.InitGridPlacementPbInfo.Direction);
		TrapDefenseComponentPb trapDefenseComponentPb = componentDataMap["TrapDefenseComponentPb"].TrapDefenseComponentPb;
		ConfigId = trapDefenseComponentPb.BuildingPbData.ConfigId;
		TrapId = 0;
		Level = trapDefenseComponentPb.BuildingPbData.BattleLevel;
		BranchId = 0;
		DefaultCost = 0;
		DeconstructReturn = trapDefenseComponentPb.BuildingPbData.DeconstructReturn;
		GridSize.Set(0.0, 0.0);
		PlacementType = ETowerDefenseEventTrapPlacementType.Ground;
		CanRotate = true;
	}

	public override void Update(ITowerDefenseEventCombatInfo other)
	{
		base.Update(other);
		if (other is ITowerDefenseEventTrapBaseInfo towerDefenseEventTrapBaseInfo)
		{
			ConfigId = towerDefenseEventTrapBaseInfo.ConfigId;
			TrapId = towerDefenseEventTrapBaseInfo.TrapId;
			Level = towerDefenseEventTrapBaseInfo.Level;
			BranchId = towerDefenseEventTrapBaseInfo.BranchId;
			DefaultCost = towerDefenseEventTrapBaseInfo.DefaultCost;
			GridSize.Set(towerDefenseEventTrapBaseInfo.GridSize.X, towerDefenseEventTrapBaseInfo.GridSize.Y);
			PlacementType = towerDefenseEventTrapBaseInfo.PlacementType;
			CanRotate = towerDefenseEventTrapBaseInfo.CanRotate;
			Degree = towerDefenseEventTrapBaseInfo.Degree;
		}
		else
		{
			ConfigId = 0;
			TrapId = 0;
			Level = 0;
			BranchId = 0;
			DefaultCost = 0;
			GridSize.Set(0.0, 0.0);
			PlacementType = ETowerDefenseEventTrapPlacementType.Ground;
			CanRotate = true;
			Degree = 0;
		}
		if (other is ITowerDefenseEventTrapInfo towerDefenseEventTrapInfo)
		{
			GridId = towerDefenseEventTrapInfo.GridId;
			Coords.Set(towerDefenseEventTrapInfo.Coords.X, towerDefenseEventTrapInfo.Coords.Y);
		}
		else
		{
			GridId = null;
			Coords.Set(0.0, 0.0);
		}
	}

	public void UpdateTransform(FVectorDouble position, FRotator rotation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Position.Set(position.X, position.Y, position.Z);
		Rotation.Set(rotation.Pitch, rotation.Yaw, rotation.Roll);
	}

	public void UpdateData(string gridId, Vector2D coords)
	{
		GridId = gridId;
		Coords.Set(coords.X, coords.Y);
	}

	public override void Reset()
	{
		base.Reset();
		ConfigId = 0;
		TrapId = 0;
		Level = 0;
		BranchId = 0;
		DefaultCost = 0;
		GridSize.Set(0.0, 0.0);
		PlacementType = ETowerDefenseEventTrapPlacementType.Ground;
		CanRotate = true;
		GridId = null;
		Coords.Set(0.0, 0.0);
		Degree = 0;
	}

	public override void Release()
	{
		Reset();
		TrapPool.Put(this);
	}

	public new ITowerDefenseEventCombatInfo Clone()
	{
		TowerDefenseEventTrapModel towerDefenseEventTrapModel = TrapPool.Get() ?? TrapPool.Create();
		towerDefenseEventTrapModel.Update(this);
		return towerDefenseEventTrapModel;
	}

	public TowerDefenseEventTrapModel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
	}
}
