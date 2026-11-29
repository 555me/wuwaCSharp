using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TCircuitConnectModeUnion
{
	public TCircuitConnectMode Type { get; set; }

	public object Value { get; set; }

	public TCircuitConnectModeUnion()
	{
		Type = TCircuitConnectMode.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICircuitConnectThreeRingsT AsICircuitConnectThreeRings()
	{
		return As<ICircuitConnectThreeRingsT>();
	}

	public static TCircuitConnectModeUnion FromICircuitConnectThreeRings(ICircuitConnectThreeRingsT _icircuitconnectthreerings)
	{
		return new TCircuitConnectModeUnion
		{
			Type = TCircuitConnectMode.ICircuitConnectThreeRings,
			Value = _icircuitconnectthreerings
		};
	}

	public ICircuitConnectTwoRingsT AsICircuitConnectTwoRings()
	{
		return As<ICircuitConnectTwoRingsT>();
	}

	public static TCircuitConnectModeUnion FromICircuitConnectTwoRings(ICircuitConnectTwoRingsT _icircuitconnecttworings)
	{
		return new TCircuitConnectModeUnion
		{
			Type = TCircuitConnectMode.ICircuitConnectTwoRings,
			Value = _icircuitconnecttworings
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCircuitConnectModeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCircuitConnectMode.ICircuitConnectThreeRings => ICircuitConnectThreeRings.Pack(builder, _o.AsICircuitConnectThreeRings()).Value, 
			TCircuitConnectMode.ICircuitConnectTwoRings => ICircuitConnectTwoRings.Pack(builder, _o.AsICircuitConnectTwoRings()).Value, 
			_ => 0, 
		};
	}
}
