using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public class EncirclePlayDataManager
{
	private readonly HexMap HexMap = new HexMap();

	private int MoveMonsterIndex;

	private int MoveMonsterEffectIndex;

	private List<MapMonster> Monsters = new List<MapMonster>();

	private Dictionary<int, LimitWall>? LimitWalls;

	private const int LIMIT_WALL_ID = 5;

	public Dictionary<int, IHexData> InitHexMap(int mapId)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Invalid comparison between Unknown and I4
		IReadOnlyList<EncircleMap> encircleMap = ActivityEncircleConfig.Instance.GetEncircleMap(mapId);
		int num = CalcMapWidth(encircleMap);
		int count = encircleMap.Count;
		Dictionary<int, IHexData> dictionary = new Dictionary<int, IHexData>();
		List<MapMonster> list = new List<MapMonster>();
		Dictionary<int, LimitWall> dictionary2 = new Dictionary<int, LimitWall>();
		for (int i = 0; i < count; i++)
		{
			for (int j = 0; j < num; j++)
			{
				IHexPos hexPos = EncircleUtils.Instance.PlanePosToHexPos(j, i);
				int? currentMapItemId = GetCurrentMapItemId(encircleMap, i, j);
				if (!currentMapItemId.HasValue)
				{
					continue;
				}
				EncircleHexType value = ActivityEncircleConfig.Instance.GetMapItemType(currentMapItemId.Value).Value;
				HexData value2 = new HexData
				{
					HexPos = hexPos,
					Type = value,
					MapId = currentMapItemId.Value
				};
				int key = EncircleUtils.Instance.HexPosToKey(hexPos);
				dictionary[key] = value2;
				if ((int)value != 2)
				{
					if ((int)value == 4)
					{
						int limitRound = int.Parse(ActivityEncircleConfig.Instance.GetMapItemMemo(currentMapItemId.Value));
						dictionary2[key] = new LimitWall(hexPos, limitRound);
					}
				}
				else
				{
					int priority = int.Parse(ActivityEncircleConfig.Instance.GetMapItemMemo(currentMapItemId.Value));
					list.Add(new MapMonster(hexPos, currentMapItemId.Value, priority));
				}
			}
		}
		HexMap.SetHexes(dictionary);
		HexMap.SetHeight(count);
		HexMap.SetWidth(num);
		Monsters = list;
		LimitWalls = dictionary2;
		return dictionary;
	}

	private static int CalcMapWidth(IReadOnlyList<EncircleMap>? encircleMaps)
	{
		int i = 1;
		if (encircleMaps == null)
		{
			return 0;
		}
		for (; !CheckColumnIsEmpty(encircleMaps, i); i++)
		{
		}
		return i - 1;
	}

	public LimitWall? GetLimitWall(int posKey)
	{
		if (LimitWalls == null)
		{
			return null;
		}
		LimitWalls.TryGetValue(posKey, out LimitWall value);
		return value;
	}

	private static bool CheckColumnIsEmpty(IReadOnlyList<EncircleMap> encircleMaps, int columnNumber)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (encircleMaps.Count <= 0)
		{
			return true;
		}
		if (!IsValidColumnNumber(columnNumber))
		{
			return true;
		}
		for (int i = 0; i < encircleMaps.Count; i++)
		{
			EncircleMap @this = encircleMaps[i];
			int[] columnArray = @this.GetColumnArray(columnNumber);
			if (columnArray != null && columnArray.Length > 0)
			{
				return false;
			}
		}
		return true;
	}

	private static int? GetCurrentMapItemId(IReadOnlyList<EncircleMap> encircleMaps, int r, int q)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		EncircleMap @this = encircleMaps[r];
		int[] columnArray = @this.GetColumnArray(q + 1);
		if (columnArray.Length == 0)
		{
			return null;
		}
		int num = Math.Clamp(EncirclePlayLevelController.Instance.GetCurrentDifficulty(), 0, columnArray.Length - 1);
		return columnArray[num];
	}

	private static bool IsValidColumnNumber(int columnNumber)
	{
		if (columnNumber >= 1)
		{
			return columnNumber <= 11;
		}
		return false;
	}

	public int GetMapHeight()
	{
		return HexMap.GetHeight();
	}

	public int GetMapWidth()
	{
		return HexMap.GetWidth();
	}

	private IHexPos ViewPosToHexPos(int? x, int? y)
	{
		return EncircleUtils.Instance.PlanePosToHexPos(x.Value, y.Value);
	}

	public bool CheckCanAddObstacle(int? x, int? y)
	{
		return HexMap.CheckCanAddObstacle(ViewPosToHexPos(x, y));
	}

	public void Clear()
	{
		HexMap.Clear();
		MoveMonsterIndex = 0;
		MoveMonsterEffectIndex = 0;
	}

	public bool TryMoveMonster()
	{
		bool result = false;
		MoveMonsterIndex %= Monsters.Count;
		MapMonster mapMonster = Monsters[MoveMonsterIndex];
		if (TryMoveMonsterHandle(mapMonster))
		{
			result = true;
		}
		else
		{
			bool flag = !mapMonster.BeCaught;
			mapMonster.BeCaught = true;
			if (!IsAllMonsterBeCaught())
			{
				if (flag)
				{
					EncirclePlayLevelController.Instance.SetMonsterDead(mapMonster.MapItemId.Value);
				}
				MoveMonsterIndex++;
				result = TryMoveMonster();
			}
		}
		MoveMonsterIndex++;
		return result;
	}

	private bool IsAllMonsterBeCaught()
	{
		foreach (MapMonster monster in Monsters)
		{
			if (!monster.BeCaught)
			{
				return false;
			}
		}
		return true;
	}

	public void TryShowMonsterMoveEffect()
	{
		if (Monsters.Count < 2)
		{
			return;
		}
		foreach (MapMonster monster in Monsters)
		{
			if (monster.BeCaught)
			{
				EncirclePlayLevelController.Instance.ShowItemMoveEffect(monster.Pos, value: false);
			}
		}
		int index = MoveMonsterEffectIndex % Monsters.Count;
		if (Monsters[index].BeCaught)
		{
			MoveMonsterEffectIndex++;
			index = MoveMonsterEffectIndex % Monsters.Count;
		}
		EncirclePlayLevelController.Instance.ShowItemMoveEffect(Monsters[index].Pos, value: true);
		MoveMonsterEffectIndex++;
	}

	private bool TryMoveMonsterHandle(MapMonster monster)
	{
		IHexPos[] optimalEscapeRoutes = HexMap.GetOptimalEscapeRoutes(monster);
		if (optimalEscapeRoutes == null)
		{
			return false;
		}
		if (EncirclePlayLevelController.Instance.GetGmLog())
		{
			List<(int, int)> list = new List<(int, int)>();
			IHexPos[] array = optimalEscapeRoutes;
			foreach (IHexPos hexPos in array)
			{
				list.Add(EncircleUtils.Instance.HexPosToPlanePos(hexPos));
			}
			Log.Instance.Info((ELogModule)103, (ELogAuthor)100, "RoutePath", new ReadOnlySpan<(string, object)>(("RoutePath", (object)list)));
		}
		MoveMonster(monster, optimalEscapeRoutes);
		return true;
	}

	private void MoveMonster(MapMonster monster, IHexPos[] path)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		IHexPos pos = monster.Pos;
		if (monster.BeTrapped)
		{
			monster.BeTrapped = false;
			EncirclePlayLevelController.Instance.ChangeViewMapType(monster.MapItemId.Value, pos, pos);
			return;
		}
		if ((int)HexMap.GetHex(path[1]).Type == 4 || (int)HexMap.GetHex(path[1]).Type == 2)
		{
			EncirclePlayLevelController.Instance.ChangeViewMapType(monster.MapItemId.Value, pos, pos);
			return;
		}
		EncirclePlayLevelController.Instance.ChangeViewMapType(monster.MapItemId.Value, path[1], pos);
		monster.Pos = path[1];
		HexMap.CheckInTrap(monster, path[1]);
		HexMap.ChangeMapType(path[1], (EncircleHexType)2);
		if (pos != null)
		{
			HexMap.ChangeMapType(pos, (EncircleHexType)0);
		}
	}

	public void AddObstacle(int? x, int? y)
	{
		IHexPos hexPos = EncircleUtils.Instance.PlanePosToHexPos(x.Value, y.Value);
		HexMap.AddObstacle(hexPos);
		EncirclePlayLevelController.Instance.ChangeViewMapType(1, hexPos, null);
	}

	public bool CheckMonsterEscape()
	{
		bool result = false;
		foreach (MapMonster monster in Monsters)
		{
			if (HexMap.IsBoundary(monster.Pos))
			{
				result = true;
			}
		}
		return result;
	}

	public bool CheckIsBoundary(IHexPos pos)
	{
		return HexMap.IsBoundary(pos);
	}

	public void PushWallLimit()
	{
		List<LimitWall> list = new List<LimitWall>();
		foreach (LimitWall value in LimitWalls.Values)
		{
			if (EncirclePlayLevelController.Instance.GetCurrentRound() >= value.LimitRound)
			{
				list.Add(value);
			}
		}
		foreach (LimitWall item in list)
		{
			EncirclePlayLevelController.Instance.ChangeViewMapType(0, item.Pos, null);
			HexMap.ChangeMapType(item.Pos, (EncircleHexType)0);
			LimitWalls?.Remove(EncircleUtils.Instance.HexPosToKey(item.Pos));
		}
		foreach (LimitWall value2 in LimitWalls.Values)
		{
			EncirclePlayLevelController.Instance.ChangeViewMapType(5, value2.Pos, null);
		}
	}

	public List<int> GetAllMonsterId()
	{
		List<int> list = new List<int>();
		foreach (MapMonster monster in Monsters)
		{
			list.Add(monster.MapItemId.Value);
		}
		return list;
	}
}
