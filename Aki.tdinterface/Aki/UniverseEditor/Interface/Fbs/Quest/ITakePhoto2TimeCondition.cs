using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITakePhoto2TimeCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IHourToHour? TimeRange
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IHourToHour).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITakePhoto2TimeCondition GetRootAsITakePhoto2TimeCondition(ByteBuffer _bb)
	{
		return GetRootAsITakePhoto2TimeCondition(_bb, default);
	}

	public static ITakePhoto2TimeCondition GetRootAsITakePhoto2TimeCondition(ByteBuffer _bb, ITakePhoto2TimeCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITakePhoto2TimeCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITakePhoto2TimeCondition> CreateITakePhoto2TimeCondition(FlatBufferBuilder builder, Offset<IHourToHour> TimeRangeOffset = default(Offset<IHourToHour>), ECompare Compare = ECompare.Eq)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTimeRange(builder, TimeRangeOffset);
		AddCompare(builder, Compare);
		return EndITakePhoto2TimeCondition(builder);
	}

	public static void StartITakePhoto2TimeCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTimeRange(FlatBufferBuilder builder, Offset<IHourToHour> timeRangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, timeRangeOffset.Value, 0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static Offset<ITakePhoto2TimeCondition> EndITakePhoto2TimeCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITakePhoto2TimeCondition>(builder.EndTable());
	}

	public ITakePhoto2TimeConditionT UnPack()
	{
		ITakePhoto2TimeConditionT takePhoto2TimeConditionT = new ITakePhoto2TimeConditionT();
		UnPackTo(takePhoto2TimeConditionT);
		return takePhoto2TimeConditionT;
	}

	public void UnPackTo(ITakePhoto2TimeConditionT _o)
	{
		_o.TimeRange = (TimeRange.HasValue ? TimeRange.Value.UnPack() : null);
		_o.Compare = Compare;
	}

	public static Offset<ITakePhoto2TimeCondition> Pack(FlatBufferBuilder builder, ITakePhoto2TimeConditionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IHourToHour> timeRangeOffset = ((_o.TimeRange == null) ? default(Offset<IHourToHour>) : IHourToHour.Pack(builder, _o.TimeRange));
		return CreateITakePhoto2TimeCondition(builder, timeRangeOffset, _o.Compare);
	}
}
