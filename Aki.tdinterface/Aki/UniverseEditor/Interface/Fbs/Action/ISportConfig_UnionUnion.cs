using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISportConfig_UnionUnion
{
	public ISportConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ISportConfig_UnionUnion()
	{
		Type = ISportConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISportConfigT AsISportConfig()
	{
		return As<ISportConfigT>();
	}

	public static ISportConfig_UnionUnion FromISportConfig(ISportConfigT _isportconfig)
	{
		return new ISportConfig_UnionUnion
		{
			Type = ISportConfig_Union.ISportConfig,
			Value = _isportconfig
		};
	}

	public ISkiConfigT AsISkiConfig()
	{
		return As<ISkiConfigT>();
	}

	public static ISportConfig_UnionUnion FromISkiConfig(ISkiConfigT _iskiconfig)
	{
		return new ISportConfig_UnionUnion
		{
			Type = ISportConfig_Union.ISkiConfig,
			Value = _iskiconfig
		};
	}

	public ISlideConfigT AsISlideConfig()
	{
		return As<ISlideConfigT>();
	}

	public static ISportConfig_UnionUnion FromISlideConfig(ISlideConfigT _islideconfig)
	{
		return new ISportConfig_UnionUnion
		{
			Type = ISportConfig_Union.ISlideConfig,
			Value = _islideconfig
		};
	}

	public IPetalGrabConfigT AsIPetalGrabConfig()
	{
		return As<IPetalGrabConfigT>();
	}

	public static ISportConfig_UnionUnion FromIPetalGrabConfig(IPetalGrabConfigT _ipetalgrabconfig)
	{
		return new ISportConfig_UnionUnion
		{
			Type = ISportConfig_Union.IPetalGrabConfig,
			Value = _ipetalgrabconfig
		};
	}

	public IPetalFlyConfigT AsIPetalFlyConfig()
	{
		return As<IPetalFlyConfigT>();
	}

	public static ISportConfig_UnionUnion FromIPetalFlyConfig(IPetalFlyConfigT _ipetalflyconfig)
	{
		return new ISportConfig_UnionUnion
		{
			Type = ISportConfig_Union.IPetalFlyConfig,
			Value = _ipetalflyconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISportConfig_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISportConfig_Union.ISportConfig => ISportConfig.Pack(builder, _o.AsISportConfig()).Value, 
			ISportConfig_Union.ISkiConfig => ISkiConfig.Pack(builder, _o.AsISkiConfig()).Value, 
			ISportConfig_Union.ISlideConfig => ISlideConfig.Pack(builder, _o.AsISlideConfig()).Value, 
			ISportConfig_Union.IPetalGrabConfig => IPetalGrabConfig.Pack(builder, _o.AsIPetalGrabConfig()).Value, 
			ISportConfig_Union.IPetalFlyConfig => IPetalFlyConfig.Pack(builder, _o.AsIPetalFlyConfig()).Value, 
			_ => 0, 
		};
	}
}
