using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TMotorAutoEjectConfigUnion
{
	public TMotorAutoEjectConfig Type { get; set; }

	public object Value { get; set; }

	public TMotorAutoEjectConfigUnion()
	{
		Type = TMotorAutoEjectConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMotorAutoEjectNextHookConfigT AsIMotorAutoEjectNextHookConfig()
	{
		return As<IMotorAutoEjectNextHookConfigT>();
	}

	public static TMotorAutoEjectConfigUnion FromIMotorAutoEjectNextHookConfig(IMotorAutoEjectNextHookConfigT _imotorautoejectnexthookconfig)
	{
		return new TMotorAutoEjectConfigUnion
		{
			Type = TMotorAutoEjectConfig.IMotorAutoEjectNextHookConfig,
			Value = _imotorautoejectnexthookconfig
		};
	}

	public IMotorAutoEjectPositionEntityConfigT AsIMotorAutoEjectPositionEntityConfig()
	{
		return As<IMotorAutoEjectPositionEntityConfigT>();
	}

	public static TMotorAutoEjectConfigUnion FromIMotorAutoEjectPositionEntityConfig(IMotorAutoEjectPositionEntityConfigT _imotorautoejectpositionentityconfig)
	{
		return new TMotorAutoEjectConfigUnion
		{
			Type = TMotorAutoEjectConfig.IMotorAutoEjectPositionEntityConfig,
			Value = _imotorautoejectpositionentityconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TMotorAutoEjectConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TMotorAutoEjectConfig.IMotorAutoEjectNextHookConfig => IMotorAutoEjectNextHookConfig.Pack(builder, _o.AsIMotorAutoEjectNextHookConfig()).Value, 
			TMotorAutoEjectConfig.IMotorAutoEjectPositionEntityConfig => IMotorAutoEjectPositionEntityConfig.Pack(builder, _o.AsIMotorAutoEjectPositionEntityConfig()).Value, 
			_ => 0, 
		};
	}
}
