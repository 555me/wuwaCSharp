using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRangeByTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Tag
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

	public float Range
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float ExitRange
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IRangeByTag GetRootAsIRangeByTag(ByteBuffer _bb)
	{
		return GetRootAsIRangeByTag(_bb, default);
	}

	public static IRangeByTag GetRootAsIRangeByTag(ByteBuffer _bb, IRangeByTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRangeByTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRangeByTag> CreateIRangeByTag(FlatBufferBuilder builder, int Tag = 0, float Range = 0f, float ExitRange = 0f, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddExitRange(builder, ExitRange);
		AddRange(builder, Range);
		AddTag(builder, Tag);
		AddNullMask(builder, NullMask);
		return EndIRangeByTag(builder);
	}

	public static void StartIRangeByTag(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTag(FlatBufferBuilder builder, int tag)
	{
		builder.AddInt(0, tag, 0);
	}

	public static void AddRange(FlatBufferBuilder builder, float range)
	{
		builder.AddFloat(1, range, 0.0);
	}

	public static void AddExitRange(FlatBufferBuilder builder, float exitRange)
	{
		builder.AddFloat(2, exitRange, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IRangeByTag> EndIRangeByTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRangeByTag>(builder.EndTable());
	}

	public IRangeByTagT UnPack()
	{
		IRangeByTagT rangeByTagT = new IRangeByTagT();
		UnPackTo(rangeByTagT);
		return rangeByTagT;
	}

	public void UnPackTo(IRangeByTagT _o)
	{
		_o.Tag = Tag;
		_o.Range = Range;
		_o.ExitRange = ExitRange;
		_o.NullMask = NullMask;
	}

	public static Offset<IRangeByTag> Pack(FlatBufferBuilder builder, IRangeByTagT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRangeByTag(builder, _o.Tag, _o.Range, _o.ExitRange, _o.NullMask);
	}
}
