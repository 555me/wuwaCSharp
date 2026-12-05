using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantStableValueTotal : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantStableValueType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantStableValueType.Region;
			}
			return (EGiantStableValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IGiantStableValueRange? Range
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IGiantStableValueRange).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantStableValueTotal GetRootAsIGiantStableValueTotal(ByteBuffer _bb)
	{
		return GetRootAsIGiantStableValueTotal(_bb, default);
	}

	public static IGiantStableValueTotal GetRootAsIGiantStableValueTotal(ByteBuffer _bb, IGiantStableValueTotal obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantStableValueTotal __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGiantStableValueTotal> CreateIGiantStableValueTotal(FlatBufferBuilder builder, EGiantStableValueType Type = EGiantStableValueType.Region, Offset<IGiantStableValueRange> RangeOffset = default(Offset<IGiantStableValueRange>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRange(builder, RangeOffset);
		AddType(builder, Type);
		return EndIGiantStableValueTotal(builder);
	}

	public static void StartIGiantStableValueTotal(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGiantStableValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRange(FlatBufferBuilder builder, Offset<IGiantStableValueRange> rangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rangeOffset.Value, 0);
	}

	public static Offset<IGiantStableValueTotal> EndIGiantStableValueTotal(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantStableValueTotal>(builder.EndTable());
	}

	public IGiantStableValueTotalT UnPack()
	{
		IGiantStableValueTotalT giantStableValueTotalT = new IGiantStableValueTotalT();
		UnPackTo(giantStableValueTotalT);
		return giantStableValueTotalT;
	}

	public void UnPackTo(IGiantStableValueTotalT _o)
	{
		_o.Type = Type;
		_o.Range = (Range.HasValue ? Range.Value.UnPack() : null);
	}

	public static Offset<IGiantStableValueTotal> Pack(FlatBufferBuilder builder, IGiantStableValueTotalT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IGiantStableValueRange> rangeOffset = ((_o.Range == null) ? default(Offset<IGiantStableValueRange>) : IGiantStableValueRange.Pack(builder, _o.Range));
		return CreateIGiantStableValueTotal(builder, _o.Type, rangeOffset);
	}
}
