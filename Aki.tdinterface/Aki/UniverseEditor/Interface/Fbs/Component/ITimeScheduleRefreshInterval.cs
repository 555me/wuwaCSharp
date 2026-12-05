using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimeScheduleRefreshInterval : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float MaxInterval
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MinInterval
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeScheduleRefreshInterval GetRootAsITimeScheduleRefreshInterval(ByteBuffer _bb)
	{
		return GetRootAsITimeScheduleRefreshInterval(_bb, default);
	}

	public static ITimeScheduleRefreshInterval GetRootAsITimeScheduleRefreshInterval(ByteBuffer _bb, ITimeScheduleRefreshInterval obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeScheduleRefreshInterval __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimeScheduleRefreshInterval> CreateITimeScheduleRefreshInterval(FlatBufferBuilder builder, float MaxInterval = 0f, float MinInterval = 0f)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMinInterval(builder, MinInterval);
		AddMaxInterval(builder, MaxInterval);
		return EndITimeScheduleRefreshInterval(builder);
	}

	public static void StartITimeScheduleRefreshInterval(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMaxInterval(FlatBufferBuilder builder, float maxInterval)
	{
		builder.AddFloat(0, maxInterval, 0.0);
	}

	public static void AddMinInterval(FlatBufferBuilder builder, float minInterval)
	{
		builder.AddFloat(1, minInterval, 0.0);
	}

	public static Offset<ITimeScheduleRefreshInterval> EndITimeScheduleRefreshInterval(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeScheduleRefreshInterval>(builder.EndTable());
	}

	public ITimeScheduleRefreshIntervalT UnPack()
	{
		ITimeScheduleRefreshIntervalT timeScheduleRefreshIntervalT = new ITimeScheduleRefreshIntervalT();
		UnPackTo(timeScheduleRefreshIntervalT);
		return timeScheduleRefreshIntervalT;
	}

	public void UnPackTo(ITimeScheduleRefreshIntervalT _o)
	{
		_o.MaxInterval = MaxInterval;
		_o.MinInterval = MinInterval;
	}

	public static Offset<ITimeScheduleRefreshInterval> Pack(FlatBufferBuilder builder, ITimeScheduleRefreshIntervalT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITimeScheduleRefreshInterval(builder, _o.MaxInterval, _o.MinInterval);
	}
}
