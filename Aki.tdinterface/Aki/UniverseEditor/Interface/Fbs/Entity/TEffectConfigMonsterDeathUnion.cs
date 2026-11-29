using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class TEffectConfigMonsterDeathUnion
{
	public TEffectConfigMonsterDeath Type { get; set; }

	public object Value { get; set; }

	public TEffectConfigMonsterDeathUnion()
	{
		Type = TEffectConfigMonsterDeath.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEffectConfigMonsterDeathT AsIEffectConfigMonsterDeath()
	{
		return As<IEffectConfigMonsterDeathT>();
	}

	public static TEffectConfigMonsterDeathUnion FromIEffectConfigMonsterDeath(IEffectConfigMonsterDeathT _ieffectconfigmonsterdeath)
	{
		return new TEffectConfigMonsterDeathUnion
		{
			Type = TEffectConfigMonsterDeath.IEffectConfigMonsterDeath,
			Value = _ieffectconfigmonsterdeath
		};
	}

	public IEffectConfigMonsterDeathGroupT AsIEffectConfigMonsterDeathGroup()
	{
		return As<IEffectConfigMonsterDeathGroupT>();
	}

	public static TEffectConfigMonsterDeathUnion FromIEffectConfigMonsterDeathGroup(IEffectConfigMonsterDeathGroupT _ieffectconfigmonsterdeathgroup)
	{
		return new TEffectConfigMonsterDeathUnion
		{
			Type = TEffectConfigMonsterDeath.IEffectConfigMonsterDeathGroup,
			Value = _ieffectconfigmonsterdeathgroup
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEffectConfigMonsterDeathUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEffectConfigMonsterDeath.IEffectConfigMonsterDeath => IEffectConfigMonsterDeath.Pack(builder, _o.AsIEffectConfigMonsterDeath()).Value, 
			TEffectConfigMonsterDeath.IEffectConfigMonsterDeathGroup => IEffectConfigMonsterDeathGroup.Pack(builder, _o.AsIEffectConfigMonsterDeathGroup()).Value, 
			_ => 0, 
		};
	}
}
