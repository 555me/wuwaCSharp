using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInfrastructureItemDeliveryType_UnionUnion
{
	public IInfrastructureItemDeliveryType_Union Type { get; set; }

	public object Value { get; set; }

	public IInfrastructureItemDeliveryType_UnionUnion()
	{
		Type = IInfrastructureItemDeliveryType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInfrastructureItemDeliveryTypeT AsIInfrastructureItemDeliveryType()
	{
		return As<IInfrastructureItemDeliveryTypeT>();
	}

	public static IInfrastructureItemDeliveryType_UnionUnion FromIInfrastructureItemDeliveryType(IInfrastructureItemDeliveryTypeT _iinfrastructureitemdeliverytype)
	{
		return new IInfrastructureItemDeliveryType_UnionUnion
		{
			Type = IInfrastructureItemDeliveryType_Union.IInfrastructureItemDeliveryType,
			Value = _iinfrastructureitemdeliverytype
		};
	}

	public IInfrastructureItemDeliveryObservatoryT AsIInfrastructureItemDeliveryObservatory()
	{
		return As<IInfrastructureItemDeliveryObservatoryT>();
	}

	public static IInfrastructureItemDeliveryType_UnionUnion FromIInfrastructureItemDeliveryObservatory(IInfrastructureItemDeliveryObservatoryT _iinfrastructureitemdeliveryobservatory)
	{
		return new IInfrastructureItemDeliveryType_UnionUnion
		{
			Type = IInfrastructureItemDeliveryType_Union.IInfrastructureItemDeliveryObservatory,
			Value = _iinfrastructureitemdeliveryobservatory
		};
	}

	public IInfrastructureItemDeliveryRoadBuildT AsIInfrastructureItemDeliveryRoadBuild()
	{
		return As<IInfrastructureItemDeliveryRoadBuildT>();
	}

	public static IInfrastructureItemDeliveryType_UnionUnion FromIInfrastructureItemDeliveryRoadBuild(IInfrastructureItemDeliveryRoadBuildT _iinfrastructureitemdeliveryroadbuild)
	{
		return new IInfrastructureItemDeliveryType_UnionUnion
		{
			Type = IInfrastructureItemDeliveryType_Union.IInfrastructureItemDeliveryRoadBuild,
			Value = _iinfrastructureitemdeliveryroadbuild
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInfrastructureItemDeliveryType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInfrastructureItemDeliveryType_Union.IInfrastructureItemDeliveryType => IInfrastructureItemDeliveryType.Pack(builder, _o.AsIInfrastructureItemDeliveryType()).Value, 
			IInfrastructureItemDeliveryType_Union.IInfrastructureItemDeliveryObservatory => IInfrastructureItemDeliveryObservatory.Pack(builder, _o.AsIInfrastructureItemDeliveryObservatory()).Value, 
			IInfrastructureItemDeliveryType_Union.IInfrastructureItemDeliveryRoadBuild => IInfrastructureItemDeliveryRoadBuild.Pack(builder, _o.AsIInfrastructureItemDeliveryRoadBuild()).Value, 
			_ => 0, 
		};
	}
}
