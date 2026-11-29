using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

internal class HexMap
{
	private Dictionary<int, IHexData>? Hexes;

	private int? Width;

	private int? Height;

	private readonly (int PosX, int PosY) DirectionUpLeft = (PosX: -1, PosY: -1);

	private readonly (int PosX, int PosY) DirectionUpRight = (PosX: 1, PosY: -1);

	private readonly (int PosX, int PosY) DirectionLeft = (PosX: -2, PosY: 0);

	private readonly (int PosX, int PosY) DirectionRight = (PosX: 2, PosY: 0);

	private readonly (int PosX, int PosY) DirectionDownLeft = (PosX: -1, PosY: 1);

	private readonly (int PosX, int PosY) DirectionDownRight = (PosX: 1, PosY: 1);

	public Dictionary<int, IHexData>? GetHexes()
	{
		return Hexes;
	}

	public void SetHexes(Dictionary<int, IHexData>? hexesInternal)
	{
		Hexes = hexesInternal;
	}

	public void Clear()
	{
		Hexes = null;
		Width = null;
		Height = null;
	}

	public int GetWidth()
	{
		return Width.Value;
	}

	public int GetHeight()
	{
		return Height.Value;
	}

	public void SetWidth(int width)
	{
		Width = width;
	}

	public void SetHeight(int height)
	{
		Height = height;
	}

	public void SetHex(IHexPos pos, IHexData? hexData)
	{
		Hexes[EncircleUtils.Instance.HexPosToKey(pos)] = hexData;
	}

	public IHexData? GetHex(IHexPos pos)
	{
		Hexes.TryGetValue(EncircleUtils.Instance.HexPosToKey(pos), out IHexData value);
		return value;
	}

	public bool CheckCanAddObstacle(IHexPos pos)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		IHexData? hex = GetHex(pos);
		if (hex == null)
		{
			return false;
		}
		return (int)hex.Type == 0;
	}

	public void CheckInTrap(MapMonster monster, IHexPos pos)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		IHexData hex = GetHex(pos);
		if (hex != null && (int)hex.Type == 3)
		{
			monster.BeTrapped = true;
			hex.Type = (EncircleHexType)0;
			SetHex(monster.Pos, hex);
		}
	}

	protected bool IsValidPos(IHexPos pos)
	{
		if (pos.PosX >= 0 && pos.PosX < Width && pos.PosY >= 0)
		{
			return pos.PosY < Height;
		}
		return false;
	}

	protected List<IHexData> GetAllHexes()
	{
		return new List<IHexData>(Hexes.Values);
	}

	private bool IsWithinMap(IHexPos pos)
	{
		if (pos.PosX >= 0 && pos.PosX < Width * 2 && pos.PosY >= 0)
		{
			return pos.PosY < Height;
		}
		return false;
	}

	public bool IsBoundary(IHexPos pos)
	{
		if (pos.PosX != 0 && pos.PosX != 1 && pos.PosX != Width * 2 - 3 && pos.PosX != Width * 2 - 2 && pos.PosY != 0)
		{
			return pos.PosY == Height - 1;
		}
		return true;
	}

	private bool IsObstacle(IHexPos pos)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		Hexes.TryGetValue(EncircleUtils.Instance.HexPosToKey(pos), out IHexData value);
		if ((value == null || (int)value.Type != 1) && (value == null || (int)value.Type != 5))
		{
			if (value == null)
			{
				return false;
			}
			return (int)value.Type == 6;
		}
		return true;
	}

	private bool IsLimitObstacle(IHexPos pos)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		Hexes.TryGetValue(EncircleUtils.Instance.HexPosToKey(pos), out IHexData value);
		if (value == null || (int)value.Type != 4)
		{
			if (value == null)
			{
				return false;
			}
			return (int)value.Type == 2;
		}
		return true;
	}

	private IHexPos[] GetPriorityOffsets(int priority)
	{
		if (priority != 1)
		{
			return new IHexPos[6]
			{
				new HexPos
				{
					PosX = DirectionDownRight.PosX,
					PosY = DirectionDownRight.PosY
				},
				new HexPos
				{
					PosX = DirectionDownLeft.PosX,
					PosY = DirectionDownLeft.PosY
				},
				new HexPos
				{
					PosX = DirectionRight.PosX,
					PosY = DirectionRight.PosY
				},
				new HexPos
				{
					PosX = DirectionLeft.PosX,
					PosY = DirectionLeft.PosY
				},
				new HexPos
				{
					PosX = DirectionUpRight.PosX,
					PosY = DirectionUpRight.PosY
				},
				new HexPos
				{
					PosX = DirectionUpLeft.PosX,
					PosY = DirectionUpLeft.PosY
				}
			};
		}
		return new IHexPos[6]
		{
			new HexPos
			{
				PosX = DirectionUpLeft.PosX,
				PosY = DirectionUpLeft.PosY
			},
			new HexPos
			{
				PosX = DirectionUpRight.PosX,
				PosY = DirectionUpRight.PosY
			},
			new HexPos
			{
				PosX = DirectionLeft.PosX,
				PosY = DirectionLeft.PosY
			},
			new HexPos
			{
				PosX = DirectionRight.PosX,
				PosY = DirectionRight.PosY
			},
			new HexPos
			{
				PosX = DirectionDownLeft.PosX,
				PosY = DirectionDownLeft.PosY
			},
			new HexPos
			{
				PosX = DirectionDownRight.PosX,
				PosY = DirectionDownRight.PosY
			}
		};
	}

	public IHexPos[]? GetOptimalEscapeRoutes(MapMonster monster)
	{
		IHexPos[] priorityOffsets = GetPriorityOffsets(monster.Priority);
		IHexPos pos = monster.Pos;
		List<IHexPos> list = new List<IHexPos>();
		List<IHexPos> list2 = new List<IHexPos>();
		Dictionary<int, IHexPos> dictionary = new Dictionary<int, IHexPos>();
		int key = EncircleUtils.Instance.HexPosToKey(pos);
		dictionary[key] = null;
		list.Add(pos);
		IHexPos hexPos = null;
		IHexPos hexPos2 = null;
		int? num = null;
		while (list.Count > 0 || list2.Count > 0)
		{
			if (list.Count == 0)
			{
				list = list2;
				list2 = new List<IHexPos>();
			}
			hexPos = list[0];
			list.RemoveAt(0);
			if (IsBoundary(hexPos))
			{
				return ReconstructPath(dictionary, hexPos);
			}
			IHexPos[] array = priorityOffsets;
			foreach (IHexPos hexPos3 in array)
			{
				hexPos2 = new HexPos
				{
					PosX = hexPos.PosX + hexPos3.PosX,
					PosY = hexPos.PosY + hexPos3.PosY
				};
				num = EncircleUtils.Instance.HexPosToKey(hexPos2);
				if (IsWithinMap(hexPos2) && !dictionary.ContainsKey(num.Value) && !IsObstacle(hexPos2))
				{
					if (IsLimitObstacle(hexPos2))
					{
						list2.Add(hexPos2);
					}
					else
					{
						list.Add(hexPos2);
					}
					dictionary[num.Value] = hexPos;
				}
			}
		}
		return null;
	}

	private IHexPos[] ReconstructPath(Dictionary<int, IHexPos?> cameFrom, IHexPos end)
	{
		List<IHexPos> list = new List<IHexPos>();
		IHexPos value = end;
		while (value != null)
		{
			list.Add(value);
			int key = EncircleUtils.Instance.HexPosToKey(value);
			cameFrom.TryGetValue(key, out value);
		}
		list.Reverse();
		return list.ToArray();
	}

	public void AddObstacle(IHexPos pos)
	{
		ChangeMapType(pos, (EncircleHexType)1);
	}

	public void ChangeMapType(IHexPos pos, EncircleHexType changeType)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		IHexData hex = GetHex(pos);
		hex.Type = changeType;
		SetHex(pos, hex);
	}
}
