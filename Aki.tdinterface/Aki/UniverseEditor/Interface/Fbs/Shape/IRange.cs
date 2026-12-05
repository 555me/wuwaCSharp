using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public struct IRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERangeType.CircleRange;
			}
			return (ERangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRange GetRootAsIRange(ByteBuffer _bb)
	{
		return GetRootAsIRange(_bb, default);
	}

	public static IRange GetRootAsIRange(ByteBuffer _bb, IRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRange> CreateIRange(FlatBufferBuilder builder, ERangeType Type = ERangeType.CircleRange)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRange(builder);
	}

	public static void StartIRange(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRange> EndIRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRange>(builder.EndTable());
	}

	public IRangeT UnPack()
	{
		IRangeT rangeT = new IRangeT();
		UnPackTo(rangeT);
		return rangeT;
	}

	public void UnPackTo(IRangeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRange> Pack(FlatBufferBuilder builder, IRangeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRange(builder, _o.Type);
	}
}
