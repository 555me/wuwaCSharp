using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterShowOnDeathConfig_UnionUnion
{
	public IMonsterShowOnDeathConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IMonsterShowOnDeathConfig_UnionUnion()
	{
		Type = IMonsterShowOnDeathConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IMonsterShowOnDeathConfigT AsIMonsterShowOnDeathConfig()
	{
		return As<IMonsterShowOnDeathConfigT>();
	}

	public static IMonsterShowOnDeathConfig_UnionUnion FromIMonsterShowOnDeathConfig(IMonsterShowOnDeathConfigT _imonstershowondeathconfig)
	{
		return new IMonsterShowOnDeathConfig_UnionUnion
		{
			Type = IMonsterShowOnDeathConfig_Union.IMonsterShowOnDeathConfig,
			Value = _imonstershowondeathconfig
		};
	}

	public IMonsterShowOnDeathEffectT AsIMonsterShowOnDeathEffect()
	{
		return As<IMonsterShowOnDeathEffectT>();
	}

	public static IMonsterShowOnDeathConfig_UnionUnion FromIMonsterShowOnDeathEffect(IMonsterShowOnDeathEffectT _imonstershowondeatheffect)
	{
		return new IMonsterShowOnDeathConfig_UnionUnion
		{
			Type = IMonsterShowOnDeathConfig_Union.IMonsterShowOnDeathEffect,
			Value = _imonstershowondeatheffect
		};
	}

	public static int Pack(FlatBufferBuilder builder, IMonsterShowOnDeathConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IMonsterShowOnDeathConfig_Union.IMonsterShowOnDeathConfig => IMonsterShowOnDeathConfig.Pack(builder, _o.AsIMonsterShowOnDeathConfig()).Value, 
			IMonsterShowOnDeathConfig_Union.IMonsterShowOnDeathEffect => IMonsterShowOnDeathEffect.Pack(builder, _o.AsIMonsterShowOnDeathEffect()).Value, 
			_ => 0, 
		};
	}
}
