using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TInfrastructureItemDeliveryOptionUnion
{
	public TInfrastructureItemDeliveryOption Type { get; set; }

	public object Value { get; set; }

	public TInfrastructureItemDeliveryOptionUnion()
	{
		Type = TInfrastructureItemDeliveryOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInfrastructureItemDeliveryObservatoryT AsIInfrastructureItemDeliveryObservatory()
	{
		return As<IInfrastructureItemDeliveryObservatoryT>();
	}

	public static TInfrastructureItemDeliveryOptionUnion FromIInfrastructureItemDeliveryObservatory(IInfrastructureItemDeliveryObservatoryT _iinfrastructureitemdeliveryobservatory)
	{
		return new TInfrastructureItemDeliveryOptionUnion
		{
			Type = TInfrastructureItemDeliveryOption.IInfrastructureItemDeliveryObservatory,
			Value = _iinfrastructureitemdeliveryobservatory
		};
	}

	public IInfrastructureItemDeliveryRoadBuildT AsIInfrastructureItemDeliveryRoadBuild()
	{
		return As<IInfrastructureItemDeliveryRoadBuildT>();
	}

	public static TInfrastructureItemDeliveryOptionUnion FromIInfrastructureItemDeliveryRoadBuild(IInfrastructureItemDeliveryRoadBuildT _iinfrastructureitemdeliveryroadbuild)
	{
		return new TInfrastructureItemDeliveryOptionUnion
		{
			Type = TInfrastructureItemDeliveryOption.IInfrastructureItemDeliveryRoadBuild,
			Value = _iinfrastructureitemdeliveryroadbuild
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInfrastructureItemDeliveryOptionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInfrastructureItemDeliveryOption.IInfrastructureItemDeliveryObservatory => IInfrastructureItemDeliveryObservatory.Pack(builder, _o.AsIInfrastructureItemDeliveryObservatory()).Value, 
			TInfrastructureItemDeliveryOption.IInfrastructureItemDeliveryRoadBuild => IInfrastructureItemDeliveryRoadBuild.Pack(builder, _o.AsIInfrastructureItemDeliveryRoadBuild()).Value, 
			_ => 0, 
		};
	}
}
