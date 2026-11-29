using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITimeRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDateTime? StartTime
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDateTime).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDateTime? EndTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDateTime).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeRange GetRootAsITimeRange(ByteBuffer _bb)
	{
		return GetRootAsITimeRange(_bb, default);
	}

	public static ITimeRange GetRootAsITimeRange(ByteBuffer _bb, ITimeRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeRange> CreateITimeRange(FlatBufferBuilder builder, Offset<IDateTime> StartTimeOffset = default(Offset<IDateTime>), Offset<IDateTime> EndTimeOffset = default(Offset<IDateTime>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEndTime(builder, EndTimeOffset);
		AddStartTime(builder, StartTimeOffset);
		return EndITimeRange(builder);
	}

	public static void StartITimeRange(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddStartTime(FlatBufferBuilder builder, Offset<IDateTime> startTimeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, startTimeOffset.Value, 0);
	}

	public static void AddEndTime(FlatBufferBuilder builder, Offset<IDateTime> endTimeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, endTimeOffset.Value, 0);
	}

	public static Offset<ITimeRange> EndITimeRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeRange>(builder.EndTable());
	}

	public ITimeRangeT UnPack()
	{
		ITimeRangeT timeRangeT = new ITimeRangeT();
		UnPackTo(timeRangeT);
		return timeRangeT;
	}

	public void UnPackTo(ITimeRangeT _o)
	{
		_o.StartTime = (StartTime.HasValue ? StartTime.Value.UnPack() : null);
		_o.EndTime = (EndTime.HasValue ? EndTime.Value.UnPack() : null);
	}

	public static Offset<ITimeRange> Pack(FlatBufferBuilder builder, ITimeRangeT _o)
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
		Offset<IDateTime> startTimeOffset = ((_o.StartTime == null) ? default(Offset<IDateTime>) : IDateTime.Pack(builder, _o.StartTime));
		Offset<IDateTime> endTimeOffset = ((_o.EndTime == null) ? default(Offset<IDateTime>) : IDateTime.Pack(builder, _o.EndTime));
		return CreateITimeRange(builder, startTimeOffset, endTimeOffset);
	}
}
