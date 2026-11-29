using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TCircuitConnectLayoutTypeUnion
{
	public TCircuitConnectLayoutType Type { get; set; }

	public object Value { get; set; }

	public TCircuitConnectLayoutTypeUnion()
	{
		Type = TCircuitConnectLayoutType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICircuitConnectCurveLayoutT AsICircuitConnectCurveLayout()
	{
		return As<ICircuitConnectCurveLayoutT>();
	}

	public static TCircuitConnectLayoutTypeUnion FromICircuitConnectCurveLayout(ICircuitConnectCurveLayoutT _icircuitconnectcurvelayout)
	{
		return new TCircuitConnectLayoutTypeUnion
		{
			Type = TCircuitConnectLayoutType.ICircuitConnectCurveLayout,
			Value = _icircuitconnectcurvelayout
		};
	}

	public ICircuitConnectOutputPortLayoutT AsICircuitConnectOutputPortLayout()
	{
		return As<ICircuitConnectOutputPortLayoutT>();
	}

	public static TCircuitConnectLayoutTypeUnion FromICircuitConnectOutputPortLayout(ICircuitConnectOutputPortLayoutT _icircuitconnectoutputportlayout)
	{
		return new TCircuitConnectLayoutTypeUnion
		{
			Type = TCircuitConnectLayoutType.ICircuitConnectOutputPortLayout,
			Value = _icircuitconnectoutputportlayout
		};
	}

	public ICircuitConnectPowerPortLayoutT AsICircuitConnectPowerPortLayout()
	{
		return As<ICircuitConnectPowerPortLayoutT>();
	}

	public static TCircuitConnectLayoutTypeUnion FromICircuitConnectPowerPortLayout(ICircuitConnectPowerPortLayoutT _icircuitconnectpowerportlayout)
	{
		return new TCircuitConnectLayoutTypeUnion
		{
			Type = TCircuitConnectLayoutType.ICircuitConnectPowerPortLayout,
			Value = _icircuitconnectpowerportlayout
		};
	}

	public ICircuitConnectStraightLayoutT AsICircuitConnectStraightLayout()
	{
		return As<ICircuitConnectStraightLayoutT>();
	}

	public static TCircuitConnectLayoutTypeUnion FromICircuitConnectStraightLayout(ICircuitConnectStraightLayoutT _icircuitconnectstraightlayout)
	{
		return new TCircuitConnectLayoutTypeUnion
		{
			Type = TCircuitConnectLayoutType.ICircuitConnectStraightLayout,
			Value = _icircuitconnectstraightlayout
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCircuitConnectLayoutTypeUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCircuitConnectLayoutType.ICircuitConnectCurveLayout => ICircuitConnectCurveLayout.Pack(builder, _o.AsICircuitConnectCurveLayout()).Value, 
			TCircuitConnectLayoutType.ICircuitConnectOutputPortLayout => ICircuitConnectOutputPortLayout.Pack(builder, _o.AsICircuitConnectOutputPortLayout()).Value, 
			TCircuitConnectLayoutType.ICircuitConnectPowerPortLayout => ICircuitConnectPowerPortLayout.Pack(builder, _o.AsICircuitConnectPowerPortLayout()).Value, 
			TCircuitConnectLayoutType.ICircuitConnectStraightLayout => ICircuitConnectStraightLayout.Pack(builder, _o.AsICircuitConnectStraightLayout()).Value, 
			_ => 0, 
		};
	}
}
