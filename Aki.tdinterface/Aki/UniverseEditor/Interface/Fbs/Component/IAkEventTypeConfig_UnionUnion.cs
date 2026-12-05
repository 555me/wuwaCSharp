using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAkEventTypeConfig_UnionUnion
{
	public IAkEventTypeConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IAkEventTypeConfig_UnionUnion()
	{
		Type = IAkEventTypeConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAkEventTypeConfigT AsIAkEventTypeConfig()
	{
		return As<IAkEventTypeConfigT>();
	}

	public static IAkEventTypeConfig_UnionUnion FromIAkEventTypeConfig(IAkEventTypeConfigT _iakeventtypeconfig)
	{
		return new IAkEventTypeConfig_UnionUnion
		{
			Type = IAkEventTypeConfig_Union.IAkEventTypeConfig,
			Value = _iakeventtypeconfig
		};
	}

	public IPointAkEventT AsIPointAkEvent()
	{
		return As<IPointAkEventT>();
	}

	public static IAkEventTypeConfig_UnionUnion FromIPointAkEvent(IPointAkEventT _ipointakevent)
	{
		return new IAkEventTypeConfig_UnionUnion
		{
			Type = IAkEventTypeConfig_Union.IPointAkEvent,
			Value = _ipointakevent
		};
	}

	public IBoxAkEventT AsIBoxAkEvent()
	{
		return As<IBoxAkEventT>();
	}

	public static IAkEventTypeConfig_UnionUnion FromIBoxAkEvent(IBoxAkEventT _iboxakevent)
	{
		return new IAkEventTypeConfig_UnionUnion
		{
			Type = IAkEventTypeConfig_Union.IBoxAkEvent,
			Value = _iboxakevent
		};
	}

	public IDefaultAkEventT AsIDefaultAkEvent()
	{
		return As<IDefaultAkEventT>();
	}

	public static IAkEventTypeConfig_UnionUnion FromIDefaultAkEvent(IDefaultAkEventT _idefaultakevent)
	{
		return new IAkEventTypeConfig_UnionUnion
		{
			Type = IAkEventTypeConfig_Union.IDefaultAkEvent,
			Value = _idefaultakevent
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAkEventTypeConfig_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAkEventTypeConfig_Union.IAkEventTypeConfig => IAkEventTypeConfig.Pack(builder, _o.AsIAkEventTypeConfig()).Value, 
			IAkEventTypeConfig_Union.IPointAkEvent => IPointAkEvent.Pack(builder, _o.AsIPointAkEvent()).Value, 
			IAkEventTypeConfig_Union.IBoxAkEvent => IBoxAkEvent.Pack(builder, _o.AsIBoxAkEvent()).Value, 
			IAkEventTypeConfig_Union.IDefaultAkEvent => IDefaultAkEvent.Pack(builder, _o.AsIDefaultAkEvent()).Value, 
			_ => 0, 
		};
	}
}
