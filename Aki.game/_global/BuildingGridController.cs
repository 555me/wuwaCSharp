using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf;
using UnrealEngine;

[Controller(0)]
public class BuildingGridController : ControllerBase
{
	private static BuildingGridController? _Instance;

	public static BuildingGridController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)28675, (Action<IMessage, CallbackStatus>)OnGridCellUpdateNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28675);
		return true;
	}

	private static void OnGridCellUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		GridCellUpdateNotify val = (GridCellUpdateNotify)msg;
		if (val != null)
		{
			BuildingGridModel.Instance.UpdateGridCell(val);
		}
	}

	private static void ForEachGridCell(Vector position, int radius, bool useDirMask, int dirMask, Action<string, FKuroBuildingGridCellVector, int> callback)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		FKuroBuildingGridIntersectingCellDelegate val = new FKuroBuildingGridIntersectingCellDelegate();
		val.Bind(callback);
		UWorld? world = GlobalData.World;
		FVectorDouble val2 = position.ToUeVector(false);
		double num = radius;
		UKuroBuildingGridSubsystem.K2_ForEachIntersectingCell((UObject)(object)world, ref val2, ref num, useDirMask, dirMask, val);
	}

	public void LandFireGrids(Vector position, int radius, bool clearCell, Action<string, FKuroBuildingGridCellVector> callback)
	{
		ForEachGridCell(position, radius, useDirMask: true, 1, (string gridId, FKuroBuildingGridCellVector coords, int cellIndex) =>
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			if (!clearCell || BuildingGridModel.Instance.IsCellPolluted(gridId, cellIndex) <= 0)
			{
				callback(gridId, coords);
			}
		});
	}

	public List<GridPlacementPbInfo> PolluteGrids(Vector position, int radius)
	{
		List<GridPlacementPbInfo> gridCells = new List<GridPlacementPbInfo>();
		ForEachGridCell(position, radius, useDirMask: true, 7, (string gridId, FKuroBuildingGridCellVector coords, int cellIndex) =>
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			if (BuildingGridModel.Instance.IsCellPolluted(gridId, cellIndex) <= 0)
			{
				GridPlacementPbInfo val = GridPlacementPbInfo.Create();
				val.ActorGuid = gridId;
				val.X = coords.X;
				val.Y = coords.Y;
				val.Direction = (GridPbDirection)0;
				gridCells.Add(val);
			}
		});
		return gridCells;
	}

	public static BuildingGridController GetOrCreateInstance()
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
		_Instance = new BuildingGridController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BuildingGridController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
