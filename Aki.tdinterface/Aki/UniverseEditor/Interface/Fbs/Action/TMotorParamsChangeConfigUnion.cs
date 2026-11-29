using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TMotorParamsChangeConfigUnion
{
	public TMotorParamsChangeConfig Type { get; set; }

	public object Value { get; set; }

	public TMotorParamsChangeConfigUnion()
	{
		Type = TMotorParamsChangeConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMotorSpeedDownConfigT AsIMotorSpeedDownConfig()
	{
		return As<IMotorSpeedDownConfigT>();
	}

	public static TMotorParamsChangeConfigUnion FromIMotorSpeedDownConfig(IMotorSpeedDownConfigT _imotorspeeddownconfig)
	{
		return new TMotorParamsChangeConfigUnion
		{
			Type = TMotorParamsChangeConfig.IMotorSpeedDownConfig,
			Value = _imotorspeeddownconfig
		};
	}

	public IMotorSpeedUpConfigT AsIMotorSpeedUpConfig()
	{
		return As<IMotorSpeedUpConfigT>();
	}

	public static TMotorParamsChangeConfigUnion FromIMotorSpeedUpConfig(IMotorSpeedUpConfigT _imotorspeedupconfig)
	{
		return new TMotorParamsChangeConfigUnion
		{
			Type = TMotorParamsChangeConfig.IMotorSpeedUpConfig,
			Value = _imotorspeedupconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMotorParamsChangeConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMotorParamsChangeConfig.IMotorSpeedDownConfig => IMotorSpeedDownConfig.Pack(builder, _o.AsIMotorSpeedDownConfig()).Value, 
			TMotorParamsChangeConfig.IMotorSpeedUpConfig => IMotorSpeedUpConfig.Pack(builder, _o.AsIMotorSpeedUpConfig()).Value, 
			_ => 0, 
		};
	}
}
