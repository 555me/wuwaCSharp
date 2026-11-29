using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICiacconaAvgBoard : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowUiType.All;
			}
			return (EShowUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EndingId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICiacconaAvgBoard GetRootAsICiacconaAvgBoard(ByteBuffer _bb)
	{
		return GetRootAsICiacconaAvgBoard(_bb, default);
	}

	public static ICiacconaAvgBoard GetRootAsICiacconaAvgBoard(ByteBuffer _bb, ICiacconaAvgBoard obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICiacconaAvgBoard __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICiacconaAvgBoard> CreateICiacconaAvgBoard(FlatBufferBuilder builder, EShowUiType Type = EShowUiType.All, int EndingId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEndingId(builder, EndingId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICiacconaAvgBoard(builder);
	}

	public static void StartICiacconaAvgBoard(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EShowUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEndingId(FlatBufferBuilder builder, int endingId)
	{
		builder.AddInt(1, endingId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ICiacconaAvgBoard> EndICiacconaAvgBoard(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICiacconaAvgBoard>(builder.EndTable());
	}

	public ICiacconaAvgBoardT UnPack()
	{
		ICiacconaAvgBoardT ciacconaAvgBoardT = new ICiacconaAvgBoardT();
		UnPackTo(ciacconaAvgBoardT);
		return ciacconaAvgBoardT;
	}

	public void UnPackTo(ICiacconaAvgBoardT _o)
	{
		_o.Type = Type;
		_o.EndingId = EndingId;
		_o.NullMask = NullMask;
	}

	public static Offset<ICiacconaAvgBoard> Pack(FlatBufferBuilder builder, ICiacconaAvgBoardT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICiacconaAvgBoard(builder, _o.Type, _o.EndingId, _o.NullMask);
	}
}
