using System;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public class EncircleUtils : Singleton
{
	private readonly int Stride = 100;

	public IHexPos[] Directions = new IHexPos[6]
	{
		new HexPos
		{
			PosX = 2,
			PosY = 0
		},
		new HexPos
		{
			PosX = 1,
			PosY = -1
		},
		new HexPos
		{
			PosX = -1,
			PosY = -1
		},
		new HexPos
		{
			PosX = -2,
			PosY = 0
		},
		new HexPos
		{
			PosX = -1,
			PosY = 1
		},
		new HexPos
		{
			PosX = 1,
			PosY = 1
		}
	};

	private static EncircleUtils? _instance;

	public static EncircleUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new EncircleUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public int PlanePosToKey(int x, int y)
	{
		return HexPosToKey(PlanePosToHexPos(x, y));
	}

	public int HexPosToKey(IHexPos pos)
	{
		return pos.PosY * Stride + pos.PosX;
	}

	public IHexPos GetPosFromKey(int id)
	{
		return new HexPos
		{
			PosX = id % Stride,
			PosY = (int)Math.Floor((double)id / (double)Stride)
		};
	}

	public IHexPos PlanePosToHexPos(int x, int y)
	{
		return new HexPos
		{
			PosX = x * 2 + (y + 1) % 2,
			PosY = y
		};
	}

	public (int PosX, int PosY) HexPosToPlanePos(IHexPos hexPos)
	{
		int posY = hexPos.PosY;
		return (PosX: (hexPos.PosX - (posY + 1) % 2) / 2, PosY: posY);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		EncircleUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static EncircleUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
