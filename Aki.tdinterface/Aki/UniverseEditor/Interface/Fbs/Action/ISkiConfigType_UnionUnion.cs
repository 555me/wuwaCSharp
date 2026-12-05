using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISkiConfigType_UnionUnion
{
	public ISkiConfigType_Union Type { get; set; }

	public object Value { get; set; }

	public ISkiConfigType_UnionUnion()
	{
		Type = ISkiConfigType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISkiConfigTypeT AsISkiConfigType()
	{
		return As<ISkiConfigTypeT>();
	}

	public static ISkiConfigType_UnionUnion FromISkiConfigType(ISkiConfigTypeT _iskiconfigtype)
	{
		return new ISkiConfigType_UnionUnion
		{
			Type = ISkiConfigType_Union.ISkiConfigType,
			Value = _iskiconfigtype
		};
	}

	public IOpenSkiConfigT AsIOpenSkiConfig()
	{
		return As<IOpenSkiConfigT>();
	}

	public static ISkiConfigType_UnionUnion FromIOpenSkiConfig(IOpenSkiConfigT _iopenskiconfig)
	{
		return new ISkiConfigType_UnionUnion
		{
			Type = ISkiConfigType_Union.IOpenSkiConfig,
			Value = _iopenskiconfig
		};
	}

	public ICloseSkiConfigT AsICloseSkiConfig()
	{
		return As<ICloseSkiConfigT>();
	}

	public static ISkiConfigType_UnionUnion FromICloseSkiConfig(ICloseSkiConfigT _icloseskiconfig)
	{
		return new ISkiConfigType_UnionUnion
		{
			Type = ISkiConfigType_Union.ICloseSkiConfig,
			Value = _icloseskiconfig
		};
	}

	public IAccelerateSkiConfigT AsIAccelerateSkiConfig()
	{
		return As<IAccelerateSkiConfigT>();
	}

	public static ISkiConfigType_UnionUnion FromIAccelerateSkiConfig(IAccelerateSkiConfigT _iaccelerateskiconfig)
	{
		return new ISkiConfigType_UnionUnion
		{
			Type = ISkiConfigType_Union.IAccelerateSkiConfig,
			Value = _iaccelerateskiconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISkiConfigType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISkiConfigType_Union.ISkiConfigType => ISkiConfigType.Pack(builder, _o.AsISkiConfigType()).Value, 
			ISkiConfigType_Union.IOpenSkiConfig => IOpenSkiConfig.Pack(builder, _o.AsIOpenSkiConfig()).Value, 
			ISkiConfigType_Union.ICloseSkiConfig => ICloseSkiConfig.Pack(builder, _o.AsICloseSkiConfig()).Value, 
			ISkiConfigType_Union.IAccelerateSkiConfig => IAccelerateSkiConfig.Pack(builder, _o.AsIAccelerateSkiConfig()).Value, 
			_ => 0, 
		};
	}
}
