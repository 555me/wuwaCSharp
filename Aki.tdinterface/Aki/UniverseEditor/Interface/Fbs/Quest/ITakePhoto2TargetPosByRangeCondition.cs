using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2TargetPosByRangeCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TRange RangeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TRange.NONE;
			}
			return (TRange)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITakePhoto2TargetPosByRangeCondition GetRootAsITakePhoto2TargetPosByRangeCondition(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2TargetPosByRangeCondition(_bb, default);
	}

	public static ITakePhoto2TargetPosByRangeCondition GetRootAsITakePhoto2TargetPosByRangeCondition(ByteBuffer _bb, ITakePhoto2TargetPosByRangeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2TargetPosByRangeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Range<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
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

	public static Offset<ITakePhoto2TargetPosByRangeCondition> CreateITakePhoto2TargetPosByRangeCondition(FlatBufferBuilder builder, TRange Range_type = TRange.NONE, int RangeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRange(builder, RangeOffset);
		AddRangeType(builder, Range_type);
		return EndITakePhoto2TargetPosByRangeCondition(builder);
	}

	public static void StartITakePhoto2TargetPosByRangeCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRangeType(FlatBufferBuilder builder, TRange rangeType)
	{
		builder.AddByte(0, (byte)rangeType, (byte)0);
	}

	public static void AddRange(FlatBufferBuilder builder, int rangeOffset)
	{
		builder.AddOffset(1, rangeOffset, 0);
	}

	public static Offset<ITakePhoto2TargetPosByRangeCondition> EndITakePhoto2TargetPosByRangeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2TargetPosByRangeCondition>(builder.EndTable());
	}

	public ITakePhoto2TargetPosByRangeConditionT UnPack()
	{
		ITakePhoto2TargetPosByRangeConditionT takePhoto2TargetPosByRangeConditionT = new ITakePhoto2TargetPosByRangeConditionT();
		UnPackTo(takePhoto2TargetPosByRangeConditionT);
		return takePhoto2TargetPosByRangeConditionT;
	}

	public void UnPackTo(ITakePhoto2TargetPosByRangeConditionT _o)
	{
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
	}

	public static Offset<ITakePhoto2TargetPosByRangeCondition> Pack(FlatBufferBuilder builder, ITakePhoto2TargetPosByRangeConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TRange range_type = ((_o.Range != null) ? _o.Range.Type : TRange.NONE);
		int rangeOffset = ((_o.Range != null) ? TRangeUnion.Pack(builder, _o.Range) : 0);
		return CreateITakePhoto2TargetPosByRangeCondition(builder, range_type, rangeOffset);
	}
}
