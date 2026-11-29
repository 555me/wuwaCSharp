using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSportStateUnion
{
	public TSportState Type { get; set; }

	public object Value { get; set; }

	public TSportStateUnion()
	{
		Type = TSportState.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPetalFlyConfigT AsIPetalFlyConfig()
	{
		return As<IPetalFlyConfigT>();
	}

	public static TSportStateUnion FromIPetalFlyConfig(IPetalFlyConfigT _ipetalflyconfig)
	{
		return new TSportStateUnion
		{
			Type = TSportState.IPetalFlyConfig,
			Value = _ipetalflyconfig
		};
	}

	public IPetalGrabConfigT AsIPetalGrabConfig()
	{
		return As<IPetalGrabConfigT>();
	}

	public static TSportStateUnion FromIPetalGrabConfig(IPetalGrabConfigT _ipetalgrabconfig)
	{
		return new TSportStateUnion
		{
			Type = TSportState.IPetalGrabConfig,
			Value = _ipetalgrabconfig
		};
	}

	public ISkiConfigT AsISkiConfig()
	{
		return As<ISkiConfigT>();
	}

	public static TSportStateUnion FromISkiConfig(ISkiConfigT _iskiconfig)
	{
		return new TSportStateUnion
		{
			Type = TSportState.ISkiConfig,
			Value = _iskiconfig
		};
	}

	public ISlideConfigT AsISlideConfig()
	{
		return As<ISlideConfigT>();
	}

	public static TSportStateUnion FromISlideConfig(ISlideConfigT _islideconfig)
	{
		return new TSportStateUnion
		{
			Type = TSportState.ISlideConfig,
			Value = _islideconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSportStateUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSportState.IPetalFlyConfig => IPetalFlyConfig.Pack(builder, _o.AsIPetalFlyConfig()).Value, 
			TSportState.IPetalGrabConfig => IPetalGrabConfig.Pack(builder, _o.AsIPetalGrabConfig()).Value, 
			TSportState.ISkiConfig => ISkiConfig.Pack(builder, _o.AsISkiConfig()).Value, 
			TSportState.ISlideConfig => ISlideConfig.Pack(builder, _o.AsISlideConfig()).Value, 
			_ => 0, 
		};
	}
}
