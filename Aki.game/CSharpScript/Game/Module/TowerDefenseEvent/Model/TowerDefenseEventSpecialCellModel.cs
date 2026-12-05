using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefenseEvent.Model;

public class TowerDefenseEventSpecialCellModel : TowerDefenseEventEntityModel, ITowerDefenseEventSpecialCellInfo, ITowerDefenseEventSpecialCellBaseInfo, ITowerDefenseEventCombatInfo, ITowerDefenseEventConfigInfo
{
	[StaticVariableRuleIgnore]
	private static readonly Pool<TowerDefenseEventSpecialCellModel> SpecialCellPool = new Pool<TowerDefenseEventSpecialCellModel>(100, (Func<TowerDefenseEventSpecialCellModel>)(() => new TowerDefenseEventSpecialCellModel()), (Action<TowerDefenseEventSpecialCellModel>)null);

	public int ConfigId { get; set; }

	public int CellType { get; set; }

	public Vector2D GridSize { get; set; } = new Vector2D();

	public string? GridId { get; set; }

	public Vector2D Coords { get; set; } = new Vector2D();

	public new static ITowerDefenseEventCombatInfo? BuildModel(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		if (!componentDataMap.ContainsKey("SimpleCombatComponentPb") || !componentDataMap.ContainsKey("GridObjectComponentPb") || !componentDataMap.TryGetValue("TrapDefenseComponentPb", out EntityComponentPb value))
		{
			return null;
		}
		if (value.TrapDefenseComponentPb.SpecialCellPbData == null)
		{
			return null;
		}
		TowerDefenseEventSpecialCellModel towerDefenseEventSpecialCellModel = SpecialCellPool.Get() ?? SpecialCellPool.Create();
		towerDefenseEventSpecialCellModel.InitFromProto(entityData, componentDataMap);
		return towerDefenseEventSpecialCellModel;
	}

	public new static void Clear()
	{
		SpecialCellPool.Clear();
	}

	public static TowerDefenseEventSpecialCellModel GetSpecialCellModel(ITowerDefenseEventTrapBaseInfo baseInfo)
	{
		TowerDefenseEventSpecialCellModel towerDefenseEventSpecialCellModel = SpecialCellPool.Get() ?? SpecialCellPool.Create();
		towerDefenseEventSpecialCellModel.Update(baseInfo);
		return towerDefenseEventSpecialCellModel;
	}

	protected override void InitFromProto(EntityPb entityData, Dictionary<string, EntityComponentPb> componentDataMap)
	{
		base.InitFromProto(entityData, componentDataMap);
		GridObjectComponentPb gridObjectComponentPb = componentDataMap["GridObjectComponentPb"].GridObjectComponentPb;
		GridId = gridObjectComponentPb.InitGridPlacementPbInfo.ActorGuid;
		Coords.Set((double)gridObjectComponentPb.InitGridPlacementPbInfo.X, (double)gridObjectComponentPb.InitGridPlacementPbInfo.Y);
		GridSize.Set(0.0, 0.0);
		TrapDefenseComponentPb trapDefenseComponentPb = componentDataMap["TrapDefenseComponentPb"].TrapDefenseComponentPb;
		ConfigId = trapDefenseComponentPb.SpecialCellPbData.ConfigId;
	}

	public override void Update(ITowerDefenseEventCombatInfo other)
	{
		base.Update(other);
		if (other is ITowerDefenseEventSpecialCellInfo towerDefenseEventSpecialCellInfo)
		{
			ConfigId = towerDefenseEventSpecialCellInfo.ConfigId;
			CellType = towerDefenseEventSpecialCellInfo.CellType;
			GridId = towerDefenseEventSpecialCellInfo.GridId;
			GridSize.Set(towerDefenseEventSpecialCellInfo.GridSize.X, towerDefenseEventSpecialCellInfo.GridSize.Y);
			Coords.Set(towerDefenseEventSpecialCellInfo.Coords.X, towerDefenseEventSpecialCellInfo.Coords.Y);
		}
		else
		{
			ConfigId = 0;
			CellType = 0;
			GridId = null;
			GridSize.Set(0.0, 0.0);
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

	public void UpdateData(string gridId, FKuroBuildingGridCellVector coords)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		GridId = gridId;
		Coords.Set((double)coords.X, (double)coords.Y);
	}

	public override void Reset()
	{
		base.Reset();
		ConfigId = 0;
		GridId = null;
		Coords.Set(0.0, 0.0);
		GridSize.Set(0.0, 0.0);
	}

	public override void Release()
	{
		Reset();
		SpecialCellPool.Put(this);
	}

	public new ITowerDefenseEventCombatInfo Clone()
	{
		TowerDefenseEventSpecialCellModel towerDefenseEventSpecialCellModel = SpecialCellPool.Get() ?? SpecialCellPool.Create();
		towerDefenseEventSpecialCellModel.Update(this);
		return towerDefenseEventSpecialCellModel;
	}

	public TowerDefenseEventSpecialCellModel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
	}
}
