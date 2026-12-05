using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorRadioDisableByAbsoluteRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorRadioDisableRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorRadioDisableRangeType.ByAreaId;
			}
			return (EMotorRadioDisableRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRange RangeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRange.NONE;
			}
			return (TRange)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ExtraRange
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorRadioDisableByAbsoluteRange GetRootAsIMotorRadioDisableByAbsoluteRange(ByteBuffer _bb)
	{
		return GetRootAsIMotorRadioDisableByAbsoluteRange(_bb, default);
	}

	public static IMotorRadioDisableByAbsoluteRange GetRootAsIMotorRadioDisableByAbsoluteRange(ByteBuffer _bb, IMotorRadioDisableByAbsoluteRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorRadioDisableByAbsoluteRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Range<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBoxRange RangeAsIBoxRange()
	{
		return this.Range<IBoxRange>().Value;
	}

	public ICircleRange RangeAsICircleRange()
	{
		return this.Range<ICircleRange>().Value;
	}

	public ICylinder RangeAsICylinder()
	{
		return this.Range<ICylinder>().Value;
	}

	public static Offset<IMotorRadioDisableByAbsoluteRange> CreateIMotorRadioDisableByAbsoluteRange(FlatBufferBuilder builder, EMotorRadioDisableRangeType Type = EMotorRadioDisableRangeType.ByAreaId, TRange Range_type = TRange.NONE, int RangeOffset = 0, int ExtraRange = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddExtraRange(builder, ExtraRange);
		AddRange(builder, RangeOffset);
		AddRangeType(builder, Range_type);
		AddType(builder, Type);
		return EndIMotorRadioDisableByAbsoluteRange(builder);
	}

	public static void StartIMotorRadioDisableByAbsoluteRange(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorRadioDisableRangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRangeType(FlatBufferBuilder builder, TRange rangeType)
	{
		builder.AddByte(1, (byte)rangeType, (byte)0);
	}

	public static void AddRange(FlatBufferBuilder builder, int rangeOffset)
	{
		builder.AddOffset(2, rangeOffset, 0);
	}

	public static void AddExtraRange(FlatBufferBuilder builder, int extraRange)
	{
		builder.AddInt(3, extraRange, 0);
	}

	public static Offset<IMotorRadioDisableByAbsoluteRange> EndIMotorRadioDisableByAbsoluteRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorRadioDisableByAbsoluteRange>(builder.EndTable());
	}

	public IMotorRadioDisableByAbsoluteRangeT UnPack()
	{
		IMotorRadioDisableByAbsoluteRangeT motorRadioDisableByAbsoluteRangeT = new IMotorRadioDisableByAbsoluteRangeT();
		UnPackTo(motorRadioDisableByAbsoluteRangeT);
		return motorRadioDisableByAbsoluteRangeT;
	}

	public void UnPackTo(IMotorRadioDisableByAbsoluteRangeT _o)
	{
		_o.Type = Type;
		_o.Range = new TRangeUnion();
		_o.Range.Type = RangeType;
		switch (RangeType)
		{
		case TRange.IBoxRange:
			_o.Range.Value = (this.Range<IBoxRange>().HasValue ? this.Range<IBoxRange>().Value.UnPack() : null);
			break;
		case TRange.ICircleRange:
			_o.Range.Value = (this.Range<ICircleRange>().HasValue ? this.Range<ICircleRange>().Value.UnPack() : null);
			break;
		case TRange.ICylinder:
			_o.Range.Value = (this.Range<ICylinder>().HasValue ? this.Range<ICylinder>().Value.UnPack() : null);
			break;
		}
		_o.ExtraRange = ExtraRange;
	}

	public static Offset<IMotorRadioDisableByAbsoluteRange> Pack(FlatBufferBuilder builder, IMotorRadioDisableByAbsoluteRangeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TRange range_type = ((_o.Range != null) ? _o.Range.Type : TRange.NONE);
		int rangeOffset = ((_o.Range != null) ? TRangeUnion.Pack(builder, _o.Range) : 0);
		return CreateIMotorRadioDisableByAbsoluteRange(builder, _o.Type, range_type, rangeOffset, _o.ExtraRange);
	}
}
