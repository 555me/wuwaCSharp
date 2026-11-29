using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TAttachTimingUnion
{
	public TAttachTiming Type { get; set; }

	public object Value { get; set; }

	public TAttachTimingUnion()
	{
		Type = TAttachTiming.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDefaultAttachTimingT AsIDefaultAttachTiming()
	{
		return As<IDefaultAttachTimingT>();
	}

	public static TAttachTimingUnion FromIDefaultAttachTiming(IDefaultAttachTimingT _idefaultattachtiming)
	{
		return new TAttachTimingUnion
		{
			Type = TAttachTiming.IDefaultAttachTiming,
			Value = _idefaultattachtiming
		};
	}

	public IOnEntityStateChangeAttachTimingT AsIOnEntityStateChangeAttachTiming()
	{
		return As<IOnEntityStateChangeAttachTimingT>();
	}

	public static TAttachTimingUnion FromIOnEntityStateChangeAttachTiming(IOnEntityStateChangeAttachTimingT _ionentitystatechangeattachtiming)
	{
		return new TAttachTimingUnion
		{
			Type = TAttachTiming.IOnEntityStateChangeAttachTiming,
			Value = _ionentitystatechangeattachtiming
		};
	}

	public IOnMoveWithSplineEndAttachTimingT AsIOnMoveWithSplineEndAttachTiming()
	{
		return As<IOnMoveWithSplineEndAttachTimingT>();
	}

	public static TAttachTimingUnion FromIOnMoveWithSplineEndAttachTiming(IOnMoveWithSplineEndAttachTimingT _ionmovewithsplineendattachtiming)
	{
		return new TAttachTimingUnion
		{
			Type = TAttachTiming.IOnMoveWithSplineEndAttachTiming,
			Value = _ionmovewithsplineendattachtiming
		};
	}

	public static int Pack(FlatBufferBuilder builder, TAttachTimingUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TAttachTiming.IDefaultAttachTiming => IDefaultAttachTiming.Pack(builder, _o.AsIDefaultAttachTiming()).Value, 
			TAttachTiming.IOnEntityStateChangeAttachTiming => IOnEntityStateChangeAttachTiming.Pack(builder, _o.AsIOnEntityStateChangeAttachTiming()).Value, 
			TAttachTiming.IOnMoveWithSplineEndAttachTiming => IOnMoveWithSplineEndAttachTiming.Pack(builder, _o.AsIOnMoveWithSplineEndAttachTiming()).Value, 
			_ => 0, 
		};
	}
}
