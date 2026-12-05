using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITeleCtrlTriggerConfig_UnionUnion
{
	public ITeleCtrlTriggerConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ITeleCtrlTriggerConfig_UnionUnion()
	{
		Type = ITeleCtrlTriggerConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITeleCtrlTriggerConfigT AsITeleCtrlTriggerConfig()
	{
		return As<ITeleCtrlTriggerConfigT>();
	}

	public static ITeleCtrlTriggerConfig_UnionUnion FromITeleCtrlTriggerConfig(ITeleCtrlTriggerConfigT _itelectrltriggerconfig)
	{
		return new ITeleCtrlTriggerConfig_UnionUnion
		{
			Type = ITeleCtrlTriggerConfig_Union.ITeleCtrlTriggerConfig,
			Value = _itelectrltriggerconfig
		};
	}

	public IMechascoutJavelinTriggerConfigT AsIMechascoutJavelinTriggerConfig()
	{
		return As<IMechascoutJavelinTriggerConfigT>();
	}

	public static ITeleCtrlTriggerConfig_UnionUnion FromIMechascoutJavelinTriggerConfig(IMechascoutJavelinTriggerConfigT _imechascoutjavelintriggerconfig)
	{
		return new ITeleCtrlTriggerConfig_UnionUnion
		{
			Type = ITeleCtrlTriggerConfig_Union.IMechascoutJavelinTriggerConfig,
			Value = _imechascoutjavelintriggerconfig
		};
	}

	public IMechascoutExplosiveBarrelTriggerConfigT AsIMechascoutExplosiveBarrelTriggerConfig()
	{
		return As<IMechascoutExplosiveBarrelTriggerConfigT>();
	}

	public static ITeleCtrlTriggerConfig_UnionUnion FromIMechascoutExplosiveBarrelTriggerConfig(IMechascoutExplosiveBarrelTriggerConfigT _imechascoutexplosivebarreltriggerconfig)
	{
		return new ITeleCtrlTriggerConfig_UnionUnion
		{
			Type = ITeleCtrlTriggerConfig_Union.IMechascoutExplosiveBarrelTriggerConfig,
			Value = _imechascoutexplosivebarreltriggerconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITeleCtrlTriggerConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITeleCtrlTriggerConfig_Union.ITeleCtrlTriggerConfig => ITeleCtrlTriggerConfig.Pack(builder, _o.AsITeleCtrlTriggerConfig()).Value, 
			ITeleCtrlTriggerConfig_Union.IMechascoutJavelinTriggerConfig => IMechascoutJavelinTriggerConfig.Pack(builder, _o.AsIMechascoutJavelinTriggerConfig()).Value, 
			ITeleCtrlTriggerConfig_Union.IMechascoutExplosiveBarrelTriggerConfig => IMechascoutExplosiveBarrelTriggerConfig.Pack(builder, _o.AsIMechascoutExplosiveBarrelTriggerConfig()).Value, 
			_ => 0, 
		};
	}
}
