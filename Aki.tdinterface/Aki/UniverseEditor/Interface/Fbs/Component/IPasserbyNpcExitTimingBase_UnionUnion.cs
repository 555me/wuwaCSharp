using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcExitTimingBase_UnionUnion
{
	public IPasserbyNpcExitTimingBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPasserbyNpcExitTimingBase_UnionUnion()
	{
		Type = IPasserbyNpcExitTimingBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPasserbyNpcExitTimingBaseT AsIPasserbyNpcExitTimingBase()
	{
		return As<IPasserbyNpcExitTimingBaseT>();
	}

	public static IPasserbyNpcExitTimingBase_UnionUnion FromIPasserbyNpcExitTimingBase(IPasserbyNpcExitTimingBaseT _ipasserbynpcexittimingbase)
	{
		return new IPasserbyNpcExitTimingBase_UnionUnion
		{
			Type = IPasserbyNpcExitTimingBase_Union.IPasserbyNpcExitTimingBase,
			Value = _ipasserbynpcexittimingbase
		};
	}

	public IPasserbyNpcLiftStopExitTimingT AsIPasserbyNpcLiftStopExitTiming()
	{
		return As<IPasserbyNpcLiftStopExitTimingT>();
	}

	public static IPasserbyNpcExitTimingBase_UnionUnion FromIPasserbyNpcLiftStopExitTiming(IPasserbyNpcLiftStopExitTimingT _ipasserbynpcliftstopexittiming)
	{
		return new IPasserbyNpcExitTimingBase_UnionUnion
		{
			Type = IPasserbyNpcExitTimingBase_Union.IPasserbyNpcLiftStopExitTiming,
			Value = _ipasserbynpcliftstopexittiming
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPasserbyNpcExitTimingBase_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPasserbyNpcExitTimingBase_Union.IPasserbyNpcExitTimingBase => IPasserbyNpcExitTimingBase.Pack(builder, _o.AsIPasserbyNpcExitTimingBase()).Value, 
			IPasserbyNpcExitTimingBase_Union.IPasserbyNpcLiftStopExitTiming => IPasserbyNpcLiftStopExitTiming.Pack(builder, _o.AsIPasserbyNpcLiftStopExitTiming()).Value, 
			_ => 0, 
		};
	}
}
