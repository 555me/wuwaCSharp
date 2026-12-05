using Google.FlatBuffers;

namespace Aki.Config;

public struct TetrisMap : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MapID
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TetrisBoardItemConfig? Column1
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(TetrisBoardItemConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TetrisBoardItemConfig? Column2
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(TetrisBoardItemConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TetrisBoardItemConfig? Column3
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(TetrisBoardItemConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TetrisBoardItemConfig? Column4
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(TetrisBoardItemConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TetrisBoardItemConfig? Column5
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(TetrisBoardItemConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TetrisBoardItemConfig? Column6
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(TetrisBoardItemConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TetrisBoardItemConfig? Column7
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(TetrisBoardItemConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TetrisBoardItemConfig? Column8
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(TetrisBoardItemConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static TetrisMap GetRootAsTetrisMap(ByteBuffer _bb)
	{
		return GetRootAsTetrisMap(_bb, default);
	}

	public static TetrisMap GetRootAsTetrisMap(ByteBuffer _bb, TetrisMap obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TetrisMap __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
