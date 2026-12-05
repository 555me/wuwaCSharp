using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.TowerDefenseEvent.Model;
using UnrealEngine;

[Model(0)]
public class BuildingGridModel : ModelBase
{
	private Pool<BuildingGridCellModel> CellModelPool;

	private FKuroBuildingGridCellVector TempGridCellVector;

	private readonly Dictionary<string, Dictionary<int, BuildingGridCellModel>> GridCellModels = new Dictionary<string, Dictionary<int, BuildingGridCellModel>>();

	private static BuildingGridModel? _Instance;

	public static BuildingGridModel Instance => _Instance;

	public BuildingGridModel()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		CellModelPool = new Pool<BuildingGridCellModel>(100, (Func<BuildingGridCellModel>)(() => new BuildingGridCellModel()), (Action<BuildingGridCellModel>)null);
		TempGridCellVector = default;
	}

	public bool UpdateGridCell(GridCellUpdateNotify data)
	{
		LevelGridPbData levelGridData = data.LevelGridData;
		GridPlacementPbInfo val = ((levelGridData != null) ? levelGridData.GridPlacementPbInfo : null);
		if (val == null)
		{
			return false;
		}
		string actorGuid = val.ActorGuid;
		int x = val.X;
		int y = val.Y;
		AKuroBuildingGrid val2 = UKuroBuildingGridSubsystem.K2_FindBuildingGrid((UObject)(object)GlobalData.World, actorGuid);
		if (val2 == null)
		{
			return false;
		}
		TempGridCellVector.X = x;
		TempGridCellVector.Y = y;
		int num = 0;
		if (!val2.GetCellIndex(ref TempGridCellVector, ref num))
		{
			return false;
		}
		int key = num;
		if (!GridCellModels.TryGetValue(actorGuid, out Dictionary<int, BuildingGridCellModel> value))
		{
			if (!data.IsAdd)
			{
				return false;
			}
			value = new Dictionary<int, BuildingGridCellModel>();
			GridCellModels[actorGuid] = value;
		}
		if (!value.TryGetValue(key, out var value2))
		{
			if (!data.IsAdd)
			{
				return false;
			}
			value2 = CellModelPool.Get();
			if (value2 == null)
			{
				value2 = CellModelPool.Create();
			}
			value[key] = value2;
		}
		if (!data.IsAdd)
		{
			value.Remove(key);
			if (value.Count == 0)
			{
				GridCellModels.Remove(actorGuid);
			}
			CellModelPool.Put(value2);
			return true;
		}
		value2.GridId = actorGuid;
		value2.X = x;
		value2.Y = y;
		value2.CreatureId = 0L;
		LevelGridPbData levelGridData2 = data.LevelGridData;
		if (((levelGridData2 != null) ? levelGridData2.PollutedGridPbData : null) != null)
		{
			value2.CreatureId = -1L;
		}
		else
		{
			LevelGridPbData levelGridData3 = data.LevelGridData;
			if (((levelGridData3 != null) ? levelGridData3.EntityGridPbData : null) != null)
			{
				value2.CreatureId = data.LevelGridData.EntityGridPbData.Id;
			}
		}
		return true;
	}

	public int IsCellPolluted(string gridId, int index)
	{
		if (!GridCellModels.TryGetValue(gridId, out Dictionary<int, BuildingGridCellModel> value))
		{
			return -1;
		}
		if (!value.TryGetValue(index, out var value2))
		{
			return -1;
		}
		ITowerDefenseEventCombatInfo entity = TowerDefenseEventModel.Instance.GetEntity(value2.CreatureId);
		if (entity is ITowerDefenseEventSpecialCellInfo { CellType: 2 })
		{
			return (int)((entity as TowerDefenseEventEntityModel)?.Uid ?? (-1));
		}
		return -1;
	}

	protected override bool OnLeaveLevel()
	{
		foreach (Dictionary<int, BuildingGridCellModel> value in GridCellModels.Values)
		{
			foreach (BuildingGridCellModel value2 in value.Values)
			{
				CellModelPool.Put(value2);
			}
			value.Clear();
		}
		GridCellModels.Clear();
		CellModelPool.Clear();
		return ((ModelBase)this).OnLeaveLevel();
	}

	public static BuildingGridModel GetOrCreateInstance()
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
		_Instance = new BuildingGridModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BuildingGridModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
