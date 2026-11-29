using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectModeBase_UnionUnion
{
	public ICircuitConnectModeBase_Union Type { get; set; }

	public object Value { get; set; }

	public ICircuitConnectModeBase_UnionUnion()
	{
		Type = ICircuitConnectModeBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICircuitConnectModeBaseT AsICircuitConnectModeBase()
	{
		return As<ICircuitConnectModeBaseT>();
	}

	public static ICircuitConnectModeBase_UnionUnion FromICircuitConnectModeBase(ICircuitConnectModeBaseT _icircuitconnectmodebase)
	{
		return new ICircuitConnectModeBase_UnionUnion
		{
			Type = ICircuitConnectModeBase_Union.ICircuitConnectModeBase,
			Value = _icircuitconnectmodebase
		};
	}

	public ICircuitConnectTwoRingsT AsICircuitConnectTwoRings()
	{
		return As<ICircuitConnectTwoRingsT>();
	}

	public static ICircuitConnectModeBase_UnionUnion FromICircuitConnectTwoRings(ICircuitConnectTwoRingsT _icircuitconnecttworings)
	{
		return new ICircuitConnectModeBase_UnionUnion
		{
			Type = ICircuitConnectModeBase_Union.ICircuitConnectTwoRings,
			Value = _icircuitconnecttworings
		};
	}

	public ICircuitConnectThreeRingsT AsICircuitConnectThreeRings()
	{
		return As<ICircuitConnectThreeRingsT>();
	}

	public static ICircuitConnectModeBase_UnionUnion FromICircuitConnectThreeRings(ICircuitConnectThreeRingsT _icircuitconnectthreerings)
	{
		return new ICircuitConnectModeBase_UnionUnion
		{
			Type = ICircuitConnectModeBase_Union.ICircuitConnectThreeRings,
			Value = _icircuitconnectthreerings
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICircuitConnectModeBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICircuitConnectModeBase_Union.ICircuitConnectModeBase => ICircuitConnectModeBase.Pack(builder, _o.AsICircuitConnectModeBase()).Value, 
			ICircuitConnectModeBase_Union.ICircuitConnectTwoRings => ICircuitConnectTwoRings.Pack(builder, _o.AsICircuitConnectTwoRings()).Value, 
			ICircuitConnectModeBase_Union.ICircuitConnectThreeRings => ICircuitConnectThreeRings.Pack(builder, _o.AsICircuitConnectThreeRings()).Value, 
			_ => 0, 
		};
	}
}
