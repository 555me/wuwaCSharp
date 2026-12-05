using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTrackingEventTypeUnion
{
	public TTrackingEventType Type { get; set; }

	public object Value { get; set; }

	public TTrackingEventTypeUnion()
	{
		Type = TTrackingEventType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEasterEggTrackingEventT AsIEasterEggTrackingEvent()
	{
		return As<IEasterEggTrackingEventT>();
	}

	public static TTrackingEventTypeUnion FromIEasterEggTrackingEvent(IEasterEggTrackingEventT _ieastereggtrackingevent)
	{
		return new TTrackingEventTypeUnion
		{
			Type = TTrackingEventType.IEasterEggTrackingEvent,
			Value = _ieastereggtrackingevent
		};
	}

	public IMotorParkourTrackingEventT AsIMotorParkourTrackingEvent()
	{
		return As<IMotorParkourTrackingEventT>();
	}

	public static TTrackingEventTypeUnion FromIMotorParkourTrackingEvent(IMotorParkourTrackingEventT _imotorparkourtrackingevent)
	{
		return new TTrackingEventTypeUnion
		{
			Type = TTrackingEventType.IMotorParkourTrackingEvent,
			Value = _imotorparkourtrackingevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTrackingEventTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTrackingEventType.IEasterEggTrackingEvent => IEasterEggTrackingEvent.Pack(builder, _o.AsIEasterEggTrackingEvent()).Value, 
			TTrackingEventType.IMotorParkourTrackingEvent => IMotorParkourTrackingEvent.Pack(builder, _o.AsIMotorParkourTrackingEvent()).Value, 
			_ => 0, 
		};
	}
}
