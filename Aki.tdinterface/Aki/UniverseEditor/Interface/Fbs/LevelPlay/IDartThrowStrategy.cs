using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartThrowStrategy : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FinalRoundZonesTypeLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FinalRoundZonesLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CatchUpZonesTypeLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CatchUpZonesLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NormalZonesTypeLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NormalZonesLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IDartStrategyError? Error
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IDartStrategyError).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IDartThrowStrategy GetRootAsIDartThrowStrategy(ByteBuffer _bb)
	{
		return GetRootAsIDartThrowStrategy(_bb, default);
	}

	public static IDartThrowStrategy GetRootAsIDartThrowStrategy(ByteBuffer _bb, IDartThrowStrategy obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartThrowStrategy __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TDartboardZone FinalRoundZonesType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TDartboardZone.NONE;
		}
		return (TDartboardZone)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? FinalRoundZones<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TDartboardZone CatchUpZonesType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TDartboardZone.NONE;
		}
		return (TDartboardZone)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? CatchUpZones<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TDartboardZone NormalZonesType(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return TDartboardZone.NONE;
		}
		return (TDartboardZone)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? NormalZones<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
