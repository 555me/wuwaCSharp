using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorParamsChangeConfig_UnionUnion
{
	public IMotorParamsChangeConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IMotorParamsChangeConfig_UnionUnion()
	{
		Type = IMotorParamsChangeConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMotorParamsChangeConfigT AsIMotorParamsChangeConfig()
	{
		return As<IMotorParamsChangeConfigT>();
	}

	public static IMotorParamsChangeConfig_UnionUnion FromIMotorParamsChangeConfig(IMotorParamsChangeConfigT _imotorparamschangeconfig)
	{
		return new IMotorParamsChangeConfig_UnionUnion
		{
			Type = IMotorParamsChangeConfig_Union.IMotorParamsChangeConfig,
			Value = _imotorparamschangeconfig
		};
	}

	public IMotorSpeedUpConfigT AsIMotorSpeedUpConfig()
	{
		return As<IMotorSpeedUpConfigT>();
	}

	public static IMotorParamsChangeConfig_UnionUnion FromIMotorSpeedUpConfig(IMotorSpeedUpConfigT _imotorspeedupconfig)
	{
		return new IMotorParamsChangeConfig_UnionUnion
		{
			Type = IMotorParamsChangeConfig_Union.IMotorSpeedUpConfig,
			Value = _imotorspeedupconfig
		};
	}

	public IMotorSpeedDownConfigT AsIMotorSpeedDownConfig()
	{
		return As<IMotorSpeedDownConfigT>();
	}

	public static IMotorParamsChangeConfig_UnionUnion FromIMotorSpeedDownConfig(IMotorSpeedDownConfigT _imotorspeeddownconfig)
	{
		return new IMotorParamsChangeConfig_UnionUnion
		{
			Type = IMotorParamsChangeConfig_Union.IMotorSpeedDownConfig,
			Value = _imotorspeeddownconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMotorParamsChangeConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMotorParamsChangeConfig_Union.IMotorParamsChangeConfig => IMotorParamsChangeConfig.Pack(builder, _o.AsIMotorParamsChangeConfig()).Value, 
			IMotorParamsChangeConfig_Union.IMotorSpeedUpConfig => IMotorSpeedUpConfig.Pack(builder, _o.AsIMotorSpeedUpConfig()).Value, 
			IMotorParamsChangeConfig_Union.IMotorSpeedDownConfig => IMotorSpeedDownConfig.Pack(builder, _o.AsIMotorSpeedDownConfig()).Value, 
			_ => 0, 
		};
	}
}
