using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TTeleCtrlTriggerConfigUnion
{
	public TTeleCtrlTriggerConfig Type { get; set; }

	public object Value { get; set; }

	public TTeleCtrlTriggerConfigUnion()
	{
		Type = TTeleCtrlTriggerConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMechascoutExplosiveBarrelTriggerConfigT AsIMechascoutExplosiveBarrelTriggerConfig()
	{
		return As<IMechascoutExplosiveBarrelTriggerConfigT>();
	}

	public static TTeleCtrlTriggerConfigUnion FromIMechascoutExplosiveBarrelTriggerConfig(IMechascoutExplosiveBarrelTriggerConfigT _imechascoutexplosivebarreltriggerconfig)
	{
		return new TTeleCtrlTriggerConfigUnion
		{
			Type = TTeleCtrlTriggerConfig.IMechascoutExplosiveBarrelTriggerConfig,
			Value = _imechascoutexplosivebarreltriggerconfig
		};
	}

	public IMechascoutJavelinTriggerConfigT AsIMechascoutJavelinTriggerConfig()
	{
		return As<IMechascoutJavelinTriggerConfigT>();
	}

	public static TTeleCtrlTriggerConfigUnion FromIMechascoutJavelinTriggerConfig(IMechascoutJavelinTriggerConfigT _imechascoutjavelintriggerconfig)
	{
		return new TTeleCtrlTriggerConfigUnion
		{
			Type = TTeleCtrlTriggerConfig.IMechascoutJavelinTriggerConfig,
			Value = _imechascoutjavelintriggerconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTeleCtrlTriggerConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTeleCtrlTriggerConfig.IMechascoutExplosiveBarrelTriggerConfig => IMechascoutExplosiveBarrelTriggerConfig.Pack(builder, _o.AsIMechascoutExplosiveBarrelTriggerConfig()).Value, 
			TTeleCtrlTriggerConfig.IMechascoutJavelinTriggerConfig => IMechascoutJavelinTriggerConfig.Pack(builder, _o.AsIMechascoutJavelinTriggerConfig()).Value, 
			_ => 0, 
		};
	}
}
