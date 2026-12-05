using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TAkEventTypeUnion
{
	public TAkEventType Type { get; set; }

	public object Value { get; set; }

	public TAkEventTypeUnion()
	{
		Type = TAkEventType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBoxAkEventT AsIBoxAkEvent()
	{
		return As<IBoxAkEventT>();
	}

	public static TAkEventTypeUnion FromIBoxAkEvent(IBoxAkEventT _iboxakevent)
	{
		return new TAkEventTypeUnion
		{
			Type = TAkEventType.IBoxAkEvent,
			Value = _iboxakevent
		};
	}

	public IDefaultAkEventT AsIDefaultAkEvent()
	{
		return As<IDefaultAkEventT>();
	}

	public static TAkEventTypeUnion FromIDefaultAkEvent(IDefaultAkEventT _idefaultakevent)
	{
		return new TAkEventTypeUnion
		{
			Type = TAkEventType.IDefaultAkEvent,
			Value = _idefaultakevent
		};
	}

	public IPointAkEventT AsIPointAkEvent()
	{
		return As<IPointAkEventT>();
	}

	public static TAkEventTypeUnion FromIPointAkEvent(IPointAkEventT _ipointakevent)
	{
		return new TAkEventTypeUnion
		{
			Type = TAkEventType.IPointAkEvent,
			Value = _ipointakevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAkEventTypeUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAkEventType.IBoxAkEvent => IBoxAkEvent.Pack(builder, _o.AsIBoxAkEvent()).Value, 
			TAkEventType.IDefaultAkEvent => IDefaultAkEvent.Pack(builder, _o.AsIDefaultAkEvent()).Value, 
			TAkEventType.IPointAkEvent => IPointAkEvent.Pack(builder, _o.AsIPointAkEvent()).Value, 
			_ => 0, 
		};
	}
}
