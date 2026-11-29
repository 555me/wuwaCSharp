using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantStableValueRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IGiantStableValue? MinValue
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IGiantStableValue).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IGiantStableValue? MaxValue
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IGiantStableValue).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantStableValueRange GetRootAsIGiantStableValueRange(ByteBuffer _bb)
	{
		return GetRootAsIGiantStableValueRange(_bb, default);
	}

	public static IGiantStableValueRange GetRootAsIGiantStableValueRange(ByteBuffer _bb, IGiantStableValueRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantStableValueRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGiantStableValueRange> CreateIGiantStableValueRange(FlatBufferBuilder builder, Offset<IGiantStableValue> MinValueOffset = default(Offset<IGiantStableValue>), Offset<IGiantStableValue> MaxValueOffset = default(Offset<IGiantStableValue>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMaxValue(builder, MaxValueOffset);
		AddMinValue(builder, MinValueOffset);
		return EndIGiantStableValueRange(builder);
	}

	public static void StartIGiantStableValueRange(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMinValue(FlatBufferBuilder builder, Offset<IGiantStableValue> minValueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, minValueOffset.Value, 0);
	}

	public static void AddMaxValue(FlatBufferBuilder builder, Offset<IGiantStableValue> maxValueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, maxValueOffset.Value, 0);
	}

	public static Offset<IGiantStableValueRange> EndIGiantStableValueRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantStableValueRange>(builder.EndTable());
	}

	public IGiantStableValueRangeT UnPack()
	{
		IGiantStableValueRangeT giantStableValueRangeT = new IGiantStableValueRangeT();
		UnPackTo(giantStableValueRangeT);
		return giantStableValueRangeT;
	}

	public void UnPackTo(IGiantStableValueRangeT _o)
	{
		_o.MinValue = (MinValue.HasValue ? MinValue.Value.UnPack() : null);
		_o.MaxValue = (MaxValue.HasValue ? MaxValue.Value.UnPack() : null);
	}

	public static Offset<IGiantStableValueRange> Pack(FlatBufferBuilder builder, IGiantStableValueRangeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IGiantStableValue> minValueOffset = ((_o.MinValue == null) ? default(Offset<IGiantStableValue>) : IGiantStableValue.Pack(builder, _o.MinValue));
		Offset<IGiantStableValue> maxValueOffset = ((_o.MaxValue == null) ? default(Offset<IGiantStableValue>) : IGiantStableValue.Pack(builder, _o.MaxValue));
		return CreateIGiantStableValueRange(builder, minValueOffset, maxValueOffset);
	}
}
