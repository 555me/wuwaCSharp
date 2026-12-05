using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAttachTiming_UnionUnion
{
	public IAttachTiming_Union Type { get; set; }

	public object Value { get; set; }

	public IAttachTiming_UnionUnion()
	{
		Type = IAttachTiming_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAttachTimingT AsIAttachTiming()
	{
		return As<IAttachTimingT>();
	}

	public static IAttachTiming_UnionUnion FromIAttachTiming(IAttachTimingT _iattachtiming)
	{
		return new IAttachTiming_UnionUnion
		{
			Type = IAttachTiming_Union.IAttachTiming,
			Value = _iattachtiming
		};
	}

	public IDefaultAttachTimingT AsIDefaultAttachTiming()
	{
		return As<IDefaultAttachTimingT>();
	}

	public static IAttachTiming_UnionUnion FromIDefaultAttachTiming(IDefaultAttachTimingT _idefaultattachtiming)
	{
		return new IAttachTiming_UnionUnion
		{
			Type = IAttachTiming_Union.IDefaultAttachTiming,
			Value = _idefaultattachtiming
		};
	}

	public IOnMoveWithSplineEndAttachTimingT AsIOnMoveWithSplineEndAttachTiming()
	{
		return As<IOnMoveWithSplineEndAttachTimingT>();
	}

	public static IAttachTiming_UnionUnion FromIOnMoveWithSplineEndAttachTiming(IOnMoveWithSplineEndAttachTimingT _ionmovewithsplineendattachtiming)
	{
		return new IAttachTiming_UnionUnion
		{
			Type = IAttachTiming_Union.IOnMoveWithSplineEndAttachTiming,
			Value = _ionmovewithsplineendattachtiming
		};
	}

	public IOnEntityStateChangeAttachTimingT AsIOnEntityStateChangeAttachTiming()
	{
		return As<IOnEntityStateChangeAttachTimingT>();
	}

	public static IAttachTiming_UnionUnion FromIOnEntityStateChangeAttachTiming(IOnEntityStateChangeAttachTimingT _ionentitystatechangeattachtiming)
	{
		return new IAttachTiming_UnionUnion
		{
			Type = IAttachTiming_Union.IOnEntityStateChangeAttachTiming,
			Value = _ionentitystatechangeattachtiming
		};
	}

	public static int Pack(FlatBufferBuilder builder, IAttachTiming_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IAttachTiming_Union.IAttachTiming => IAttachTiming.Pack(builder, _o.AsIAttachTiming()).Value, 
			IAttachTiming_Union.IDefaultAttachTiming => IDefaultAttachTiming.Pack(builder, _o.AsIDefaultAttachTiming()).Value, 
			IAttachTiming_Union.IOnMoveWithSplineEndAttachTiming => IOnMoveWithSplineEndAttachTiming.Pack(builder, _o.AsIOnMoveWithSplineEndAttachTiming()).Value, 
			IAttachTiming_Union.IOnEntityStateChangeAttachTiming => IOnEntityStateChangeAttachTiming.Pack(builder, _o.AsIOnEntityStateChangeAttachTiming()).Value, 
			_ => 0, 
		};
	}
}
