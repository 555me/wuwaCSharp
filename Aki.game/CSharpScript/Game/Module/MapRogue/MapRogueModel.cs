using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.MapRogue;

[Model(0)]
public class MapRogueModel : ModelBase
{
	public MapRogueGameInfo? GameInfo;

	protected List<MapRogueOp> GameOpList = new List<MapRogueOp>();

	protected Dictionary<int, MapRogueOp> GameOpMap = new Dictionary<int, MapRogueOp>();

	private int CurrencyItemId;

	private int RoleLevel;

	private int RoleMaxStar;

	private bool DebugMode;

	private static MapRogueModel? _Instance;

	public static MapRogueModel Instance => _Instance;

	public void RefreshGameInfo(IGameInfoInitData gameInfo)
	{
		if (GameInfo == null)
		{
			GameInfo = new MapRogueGameInfo();
		}
		GameInfo.Refresh(gameInfo);
		CurrencyItemId = gameInfo.CurrencyItemId;
		RoleLevel = gameInfo.RoleLevel;
		RoleMaxStar = gameInfo.RoleMaxStar;
	}

	public void ResetGameInfo()
	{
		GameInfo?.Clear();
		GameInfo = null;
		GameOpList.Clear();
	}

	public void GenerateOpList(IList<RogueResOpData> dataList)
	{
		GameOpList.Clear();
		foreach (RogueResOpData data in dataList)
		{
			AddOpData(data, emitSort: false);
		}
		GameOpList.Sort(SortOpData);
		PrintAllOpList();
	}

	public void PrintAllOpList()
	{
		Log instance = Log.Instance;
		(string, object) reference = ("InBattle", GameInfo?.InBattle);
		instance.Info((ELogModule)221, (ELogAuthor)38, "[MapRogue] 指令队列打印开始", new ReadOnlySpan<(string, object)>(in reference));
		for (int i = 0; i < GameOpList.Count; i++)
		{
			MapRogueOp mapRogueOp = GameOpList[i];
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Index", i);
			buffer[1] = ("Data", mapRogueOp.ToString());
			instance2.Info((ELogModule)221, (ELogAuthor)38, "[MapRogue] 指令", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void AddOpData(RogueResOpData data, bool emitSort = true)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		MapRogueOp mapRogueOp = null;
		RogueResOpType rogueResOpType = data.RogueResOpType;
		switch (rogueResOpType - 1)
		{
		case 0:
			mapRogueOp = new MapRogueOpMove(GameInfo?.PlayerGridIndex ?? 0);
			break;
		case 3:
			mapRogueOp = new MapRogueOpShowView();
			break;
		case 2:
			mapRogueOp = new MapRogueOpSelectView();
			break;
		case 1:
			mapRogueOp = new MapRogueOpGridEvent();
			break;
		case 4:
			mapRogueOp = new MapRogueOpGotoLevelPlay();
			break;
		case 5:
			mapRogueOp = new MapRogueOpRoleBuffBondLinkId();
			break;
		case 8:
			mapRogueOp = new MapRogueOpFallback();
			break;
		case 9:
			mapRogueOp = new MapRogueOpGridFocus();
			break;
		case 10:
			mapRogueOp = new MapRogueOpTeleport();
			break;
		case 11:
			mapRogueOp = new MapRogueOpChangeEvent();
			break;
		}
		if (mapRogueOp != null)
		{
			mapRogueOp.Update(data, GameInfo);
			GameOpList.Add(mapRogueOp);
			GameOpMap[data.IncId] = mapRogueOp;
			if (emitSort)
			{
				GameOpList.Sort(SortOpData);
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Index", GameOpList.Count - 1);
			buffer[1] = ("Data", mapRogueOp.ToString());
			instance.Info((ELogModule)221, (ELogAuthor)38, "[MapRogue] 新增指令", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void RemoveOpData(int incId)
	{
		if (GameInfo != null && GameOpMap.TryGetValue(incId, out MapRogueOp value))
		{
			value.Delete(GameInfo);
			int num = GameOpList.FindIndex((MapRogueOp op) => op.IncId == incId);
			if (num != -1)
			{
				GameOpList.RemoveAt(num);
			}
			GameOpMap.Remove(incId);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Index", num);
			buffer[1] = ("IncId", incId);
			instance.Info((ELogModule)221, (ELogAuthor)38, "[MapRogue] 删除指令", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void UpdateOpData(RogueResOpData data)
	{
		if (GameOpMap.TryGetValue(data.IncId, out MapRogueOp value))
		{
			value.Update(data, GameInfo);
		}
	}

	private int SortOpData(MapRogueOp opA, MapRogueOp opB)
	{
		return opB.Priority - opA.Priority;
	}

	public MapRogueOp? GetOpData(int incId)
	{
		GameOpMap.TryGetValue(incId, out MapRogueOp value);
		return value;
	}

	public List<MapRogueOp> GetAllOpData()
	{
		return GameOpList;
	}

	public List<MapRogueOp> GetOpDataByType(RogueResOpType type)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		List<MapRogueOp> list = new List<MapRogueOp>();
		foreach (MapRogueOp gameOp in GameOpList)
		{
			if (gameOp.Type == type)
			{
				list.Add(gameOp);
			}
		}
		return list;
	}

	public void ExecuteOpData(int incId, Action<bool>? callback = null)
	{
		if (GameInfo != null && GameOpMap.TryGetValue(incId, out MapRogueOp value))
		{
			value?.Execute(GameInfo, callback);
		}
	}

	public void ExecuteOpDataList()
	{
		if (GameInfo != null)
		{
			if (GameOpList.Count > 0)
			{
				MapRogueOp mapRogueOp = GameOpList[GameOpList.Count - 1];
				GameInfo.GameStage = EMapRogueGameStage.Wait;
				mapRogueOp.StartExecute(GameInfo);
			}
			else
			{
				GameInfo.GameStage = EMapRogueGameStage.Norm;
			}
		}
	}

	public List<MapGridData> CreateMapGridDataList(IList<RogueResGridData> dataList, int randomSeed)
	{
		SeedRandomUtil seedRandomUtil = new SeedRandomUtil();
		seedRandomUtil.SetSeed(randomSeed);
		List<MapGridData> list = new List<MapGridData>();
		for (int i = 0; i < dataList.Count; i++)
		{
			RogueResGridData data = dataList[i];
			MapGridData mapGridData = new MapGridData();
			mapGridData.RefreshByServer(data);
			mapGridData.GridIndex = i;
			SetGridType(mapGridData, seedRandomUtil);
			list.Add(mapGridData);
		}
		return list;
	}

	public void RefreshMapGridData(int index, RogueResGridData data)
	{
		if (index >= GameInfo.MapGrids.Count)
		{
			return;
		}
		MapGridData mapGridData = GameInfo.MapGrids[index];
		if (mapGridData != null)
		{
			int gridTypeId = mapGridData.GridTypeId;
			bool isExplore = mapGridData.IsExplore;
			mapGridData.RefreshByServer(data);
			if (gridTypeId != mapGridData.GridTypeId)
			{
				SeedRandomUtil seedRandomUtil = new SeedRandomUtil();
				seedRandomUtil.SetSeed(GameInfo.RandomSeed);
				SetGridType(mapGridData, seedRandomUtil);
			}
			GameInfo.RefreshGrid(index, isExplore != mapGridData.IsExplore);
		}
	}

	private void SetGridType(MapGridData gridData, SeedRandomUtil seedRandomUtil)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable gridMapTypeConfigById = MapRogueConfig.Instance.GetGridMapTypeConfigById(gridData.GridTypeId);
		if (gridMapTypeConfigById.HasValue)
		{
			RogueResGridMapType value = gridMapTypeConfigById.Value;
			List<int> weights = new List<int>(value.GroundPath().Values);
			gridData.GroundPathIndex = seedRandomUtil.WeightedRandom(weights);
			value = gridMapTypeConfigById.Value;
			Dictionary<string, int> dictionary = value.DecorationPath();
			if (dictionary != null && dictionary.Count > 0)
			{
				List<int> weights2 = new List<int>(dictionary.Values);
				gridData.ExtraPathIndex = seedRandomUtil.WeightedRandom(weights2);
			}
			else
			{
				gridData.ExtraPathIndex = -1;
			}
		}
	}

	public IRogueGetListItemData? ShiftGetItemData()
	{
		if (GameInfo == null)
		{
			return null;
		}
		return GameInfo.ShiftGetItemData();
	}

	public int GetRogueCurrencyItemId()
	{
		return CurrencyItemId;
	}

	public int GetRogueRoleLevel()
	{
		return RoleLevel;
	}

	public void SetRoleLevel(int level)
	{
		RoleLevel = level;
	}

	public int GetRogueRoleMaxStar()
	{
		return RoleMaxStar;
	}

	public int GetExploredGridCount()
	{
		int num = 0;
		foreach (MapGridData mapGrid in GameInfo.MapGrids)
		{
			num += (mapGrid.IsExplore ? 1 : 0);
		}
		return num;
	}

	public bool GetDebugMode()
	{
		return false;
	}

	public void SetDebugMode(bool bOn)
	{
		DebugMode = bOn;
	}

	public static MapRogueModel GetOrCreateInstance()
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
		_Instance = new MapRogueModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MapRogueModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
