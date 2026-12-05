using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSkiConfigUnion
{
	public TSkiConfig Type { get; set; }

	public object Value { get; set; }

	public TSkiConfigUnion()
	{
		Type = TSkiConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAccelerateSkiConfigT AsIAccelerateSkiConfig()
	{
		return As<IAccelerateSkiConfigT>();
	}

	public static TSkiConfigUnion FromIAccelerateSkiConfig(IAccelerateSkiConfigT _iaccelerateskiconfig)
	{
		return new TSkiConfigUnion
		{
			Type = TSkiConfig.IAccelerateSkiConfig,
			Value = _iaccelerateskiconfig
		};
	}

	public ICloseSkiConfigT AsICloseSkiConfig()
	{
		return As<ICloseSkiConfigT>();
	}

	public static TSkiConfigUnion FromICloseSkiConfig(ICloseSkiConfigT _icloseskiconfig)
	{
		return new TSkiConfigUnion
		{
			Type = TSkiConfig.ICloseSkiConfig,
			Value = _icloseskiconfig
		};
	}

	public IOpenSkiConfigT AsIOpenSkiConfig()
	{
		return As<IOpenSkiConfigT>();
	}

	public static TSkiConfigUnion FromIOpenSkiConfig(IOpenSkiConfigT _iopenskiconfig)
	{
		return new TSkiConfigUnion
		{
			Type = TSkiConfig.IOpenSkiConfig,
			Value = _iopenskiconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSkiConfigUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSkiConfig.IAccelerateSkiConfig => IAccelerateSkiConfig.Pack(builder, _o.AsIAccelerateSkiConfig()).Value, 
			TSkiConfig.ICloseSkiConfig => ICloseSkiConfig.Pack(builder, _o.AsICloseSkiConfig()).Value, 
			TSkiConfig.IOpenSkiConfig => IOpenSkiConfig.Pack(builder, _o.AsIOpenSkiConfig()).Value, 
			_ => 0, 
		};
	}
}
