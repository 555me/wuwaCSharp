using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehicleTypedConfig_UnionUnion
{
	public IVehicleTypedConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IVehicleTypedConfig_UnionUnion()
	{
		Type = IVehicleTypedConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVehicleTypedConfigT AsIVehicleTypedConfig()
	{
		return As<IVehicleTypedConfigT>();
	}

	public static IVehicleTypedConfig_UnionUnion FromIVehicleTypedConfig(IVehicleTypedConfigT _ivehicletypedconfig)
	{
		return new IVehicleTypedConfig_UnionUnion
		{
			Type = IVehicleTypedConfig_Union.IVehicleTypedConfig,
			Value = _ivehicletypedconfig
		};
	}

	public IVehicleTypedMotorConfigT AsIVehicleTypedMotorConfig()
	{
		return As<IVehicleTypedMotorConfigT>();
	}

	public static IVehicleTypedConfig_UnionUnion FromIVehicleTypedMotorConfig(IVehicleTypedMotorConfigT _ivehicletypedmotorconfig)
	{
		return new IVehicleTypedConfig_UnionUnion
		{
			Type = IVehicleTypedConfig_Union.IVehicleTypedMotorConfig,
			Value = _ivehicletypedmotorconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVehicleTypedConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVehicleTypedConfig_Union.IVehicleTypedConfig => IVehicleTypedConfig.Pack(builder, _o.AsIVehicleTypedConfig()).Value, 
			IVehicleTypedConfig_Union.IVehicleTypedMotorConfig => IVehicleTypedMotorConfig.Pack(builder, _o.AsIVehicleTypedMotorConfig()).Value, 
			_ => 0, 
		};
	}
}
