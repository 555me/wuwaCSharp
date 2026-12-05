using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRoadNetworkNavigationType_UnionUnion
{
	public IRoadNetworkNavigationType_Union Type { get; set; }

	public object Value { get; set; }

	public IRoadNetworkNavigationType_UnionUnion()
	{
		Type = IRoadNetworkNavigationType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRoadNetworkNavigationTypeT AsIRoadNetworkNavigationType()
	{
		return As<IRoadNetworkNavigationTypeT>();
	}

	public static IRoadNetworkNavigationType_UnionUnion FromIRoadNetworkNavigationType(IRoadNetworkNavigationTypeT _iroadnetworknavigationtype)
	{
		return new IRoadNetworkNavigationType_UnionUnion
		{
			Type = IRoadNetworkNavigationType_Union.IRoadNetworkNavigationType,
			Value = _iroadnetworknavigationtype
		};
	}

	public ITrafficNavigationConfigT AsITrafficNavigationConfig()
	{
		return As<ITrafficNavigationConfigT>();
	}

	public static IRoadNetworkNavigationType_UnionUnion FromITrafficNavigationConfig(ITrafficNavigationConfigT _itrafficnavigationconfig)
	{
		return new IRoadNetworkNavigationType_UnionUnion
		{
			Type = IRoadNetworkNavigationType_Union.ITrafficNavigationConfig,
			Value = _itrafficnavigationconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRoadNetworkNavigationType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRoadNetworkNavigationType_Union.IRoadNetworkNavigationType => IRoadNetworkNavigationType.Pack(builder, _o.AsIRoadNetworkNavigationType()).Value, 
			IRoadNetworkNavigationType_Union.ITrafficNavigationConfig => ITrafficNavigationConfig.Pack(builder, _o.AsITrafficNavigationConfig()).Value, 
			_ => 0, 
		};
	}
}
