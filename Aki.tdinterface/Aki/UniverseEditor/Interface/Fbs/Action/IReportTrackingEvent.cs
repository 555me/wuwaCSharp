using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IReportTrackingEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTrackingEventType TrackingEventTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTrackingEventType.NONE;
			}
			return (TTrackingEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IReportTrackingEvent GetRootAsIReportTrackingEvent(ByteBuffer _bb)
	{
		return GetRootAsIReportTrackingEvent(_bb, default);
	}

	public static IReportTrackingEvent GetRootAsIReportTrackingEvent(ByteBuffer _bb, IReportTrackingEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReportTrackingEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TrackingEventType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IEasterEggTrackingEvent TrackingEventTypeAsIEasterEggTrackingEvent()
	{
		return this.TrackingEventType<IEasterEggTrackingEvent>().Value;
	}

	public IMotorParkourTrackingEvent TrackingEventTypeAsIMotorParkourTrackingEvent()
	{
		return this.TrackingEventType<IMotorParkourTrackingEvent>().Value;
	}

	public static Offset<IReportTrackingEvent> CreateIReportTrackingEvent(FlatBufferBuilder builder, TTrackingEventType TrackingEventType_type = TTrackingEventType.NONE, int TrackingEventTypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTrackingEventType(builder, TrackingEventTypeOffset);
		AddTrackingEventTypeType(builder, TrackingEventType_type);
		return EndIReportTrackingEvent(builder);
	}

	public static void StartIReportTrackingEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTrackingEventTypeType(FlatBufferBuilder builder, TTrackingEventType trackingEventTypeType)
	{
		builder.AddByte(0, (byte)trackingEventTypeType, (byte)0);
	}

	public static void AddTrackingEventType(FlatBufferBuilder builder, int trackingEventTypeOffset)
	{
		builder.AddOffset(1, trackingEventTypeOffset, 0);
	}

	public static Offset<IReportTrackingEvent> EndIReportTrackingEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReportTrackingEvent>(builder.EndTable());
	}

	public IReportTrackingEventT UnPack()
	{
		IReportTrackingEventT reportTrackingEventT = new IReportTrackingEventT();
		UnPackTo(reportTrackingEventT);
		return reportTrackingEventT;
	}

	public void UnPackTo(IReportTrackingEventT _o)
	{
		_o.TrackingEventType = new TTrackingEventTypeUnion();
		_o.TrackingEventType.Type = TrackingEventTypeType;
		switch (TrackingEventTypeType)
		{
		case TTrackingEventType.IEasterEggTrackingEvent:
			_o.TrackingEventType.Value = (this.TrackingEventType<IEasterEggTrackingEvent>().HasValue ? this.TrackingEventType<IEasterEggTrackingEvent>().Value.UnPack() : null);
			break;
		case TTrackingEventType.IMotorParkourTrackingEvent:
			_o.TrackingEventType.Value = (this.TrackingEventType<IMotorParkourTrackingEvent>().HasValue ? this.TrackingEventType<IMotorParkourTrackingEvent>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IReportTrackingEvent> Pack(FlatBufferBuilder builder, IReportTrackingEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTrackingEventType trackingEventType_type = ((_o.TrackingEventType != null) ? _o.TrackingEventType.Type : TTrackingEventType.NONE);
		int trackingEventTypeOffset = ((_o.TrackingEventType != null) ? TTrackingEventTypeUnion.Pack(builder, _o.TrackingEventType) : 0);
		return CreateIReportTrackingEvent(builder, trackingEventType_type, trackingEventTypeOffset);
	}
}
