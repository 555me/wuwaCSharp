using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITrackingEventTypeBase_UnionUnion
{
	public ITrackingEventTypeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITrackingEventTypeBase_UnionUnion()
	{
		Type = ITrackingEventTypeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrackingEventTypeBaseT AsITrackingEventTypeBase()
	{
		return As<ITrackingEventTypeBaseT>();
	}

	public static ITrackingEventTypeBase_UnionUnion FromITrackingEventTypeBase(ITrackingEventTypeBaseT _itrackingeventtypebase)
	{
		return new ITrackingEventTypeBase_UnionUnion
		{
			Type = ITrackingEventTypeBase_Union.ITrackingEventTypeBase,
			Value = _itrackingeventtypebase
		};
	}

	public IEasterEggTrackingEventT AsIEasterEggTrackingEvent()
	{
		return As<IEasterEggTrackingEventT>();
	}

	public static ITrackingEventTypeBase_UnionUnion FromIEasterEggTrackingEvent(IEasterEggTrackingEventT _ieastereggtrackingevent)
	{
		return new ITrackingEventTypeBase_UnionUnion
		{
			Type = ITrackingEventTypeBase_Union.IEasterEggTrackingEvent,
			Value = _ieastereggtrackingevent
		};
	}

	public IMotorParkourTrackingEventT AsIMotorParkourTrackingEvent()
	{
		return As<IMotorParkourTrackingEventT>();
	}

	public static ITrackingEventTypeBase_UnionUnion FromIMotorParkourTrackingEvent(IMotorParkourTrackingEventT _imotorparkourtrackingevent)
	{
		return new ITrackingEventTypeBase_UnionUnion
		{
			Type = ITrackingEventTypeBase_Union.IMotorParkourTrackingEvent,
			Value = _imotorparkourtrackingevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITrackingEventTypeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITrackingEventTypeBase_Union.ITrackingEventTypeBase => ITrackingEventTypeBase.Pack(builder, _o.AsITrackingEventTypeBase()).Value, 
			ITrackingEventTypeBase_Union.IEasterEggTrackingEvent => IEasterEggTrackingEvent.Pack(builder, _o.AsIEasterEggTrackingEvent()).Value, 
			ITrackingEventTypeBase_Union.IMotorParkourTrackingEvent => IMotorParkourTrackingEvent.Pack(builder, _o.AsIMotorParkourTrackingEvent()).Value, 
			_ => 0, 
		};
	}
}
