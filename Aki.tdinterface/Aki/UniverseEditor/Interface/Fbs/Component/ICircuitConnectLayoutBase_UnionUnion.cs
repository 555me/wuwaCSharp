using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectLayoutBase_UnionUnion
{
	public ICircuitConnectLayoutBase_Union Type { get; set; }

	public object Value { get; set; }

	public ICircuitConnectLayoutBase_UnionUnion()
	{
		Type = ICircuitConnectLayoutBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICircuitConnectLayoutBaseT AsICircuitConnectLayoutBase()
	{
		return As<ICircuitConnectLayoutBaseT>();
	}

	public static ICircuitConnectLayoutBase_UnionUnion FromICircuitConnectLayoutBase(ICircuitConnectLayoutBaseT _icircuitconnectlayoutbase)
	{
		return new ICircuitConnectLayoutBase_UnionUnion
		{
			Type = ICircuitConnectLayoutBase_Union.ICircuitConnectLayoutBase,
			Value = _icircuitconnectlayoutbase
		};
	}

	public ICircuitConnectStraightLayoutT AsICircuitConnectStraightLayout()
	{
		return As<ICircuitConnectStraightLayoutT>();
	}

	public static ICircuitConnectLayoutBase_UnionUnion FromICircuitConnectStraightLayout(ICircuitConnectStraightLayoutT _icircuitconnectstraightlayout)
	{
		return new ICircuitConnectLayoutBase_UnionUnion
		{
			Type = ICircuitConnectLayoutBase_Union.ICircuitConnectStraightLayout,
			Value = _icircuitconnectstraightlayout
		};
	}

	public ICircuitConnectCurveLayoutT AsICircuitConnectCurveLayout()
	{
		return As<ICircuitConnectCurveLayoutT>();
	}

	public static ICircuitConnectLayoutBase_UnionUnion FromICircuitConnectCurveLayout(ICircuitConnectCurveLayoutT _icircuitconnectcurvelayout)
	{
		return new ICircuitConnectLayoutBase_UnionUnion
		{
			Type = ICircuitConnectLayoutBase_Union.ICircuitConnectCurveLayout,
			Value = _icircuitconnectcurvelayout
		};
	}

	public ICircuitConnectPowerPortLayoutT AsICircuitConnectPowerPortLayout()
	{
		return As<ICircuitConnectPowerPortLayoutT>();
	}

	public static ICircuitConnectLayoutBase_UnionUnion FromICircuitConnectPowerPortLayout(ICircuitConnectPowerPortLayoutT _icircuitconnectpowerportlayout)
	{
		return new ICircuitConnectLayoutBase_UnionUnion
		{
			Type = ICircuitConnectLayoutBase_Union.ICircuitConnectPowerPortLayout,
			Value = _icircuitconnectpowerportlayout
		};
	}

	public ICircuitConnectOutputPortLayoutT AsICircuitConnectOutputPortLayout()
	{
		return As<ICircuitConnectOutputPortLayoutT>();
	}

	public static ICircuitConnectLayoutBase_UnionUnion FromICircuitConnectOutputPortLayout(ICircuitConnectOutputPortLayoutT _icircuitconnectoutputportlayout)
	{
		return new ICircuitConnectLayoutBase_UnionUnion
		{
			Type = ICircuitConnectLayoutBase_Union.ICircuitConnectOutputPortLayout,
			Value = _icircuitconnectoutputportlayout
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICircuitConnectLayoutBase_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICircuitConnectLayoutBase_Union.ICircuitConnectLayoutBase => ICircuitConnectLayoutBase.Pack(builder, _o.AsICircuitConnectLayoutBase()).Value, 
			ICircuitConnectLayoutBase_Union.ICircuitConnectStraightLayout => ICircuitConnectStraightLayout.Pack(builder, _o.AsICircuitConnectStraightLayout()).Value, 
			ICircuitConnectLayoutBase_Union.ICircuitConnectCurveLayout => ICircuitConnectCurveLayout.Pack(builder, _o.AsICircuitConnectCurveLayout()).Value, 
			ICircuitConnectLayoutBase_Union.ICircuitConnectPowerPortLayout => ICircuitConnectPowerPortLayout.Pack(builder, _o.AsICircuitConnectPowerPortLayout()).Value, 
			ICircuitConnectLayoutBase_Union.ICircuitConnectOutputPortLayout => ICircuitConnectOutputPortLayout.Pack(builder, _o.AsICircuitConnectOutputPortLayout()).Value, 
			_ => 0, 
		};
	}
}
