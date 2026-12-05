using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEffectConfigBase_UnionUnion
{
	public IEffectConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IEffectConfigBase_UnionUnion()
	{
		Type = IEffectConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEffectConfigBaseT AsIEffectConfigBase()
	{
		return As<IEffectConfigBaseT>();
	}

	public static IEffectConfigBase_UnionUnion FromIEffectConfigBase(IEffectConfigBaseT _ieffectconfigbase)
	{
		return new IEffectConfigBase_UnionUnion
		{
			Type = IEffectConfigBase_Union.IEffectConfigBase,
			Value = _ieffectconfigbase
		};
	}

	public IEffectConfigMonsterDeathT AsIEffectConfigMonsterDeath()
	{
		return As<IEffectConfigMonsterDeathT>();
	}

	public static IEffectConfigBase_UnionUnion FromIEffectConfigMonsterDeath(IEffectConfigMonsterDeathT _ieffectconfigmonsterdeath)
	{
		return new IEffectConfigBase_UnionUnion
		{
			Type = IEffectConfigBase_Union.IEffectConfigMonsterDeath,
			Value = _ieffectconfigmonsterdeath
		};
	}

	public IEffectConfigMonsterDeathGroupT AsIEffectConfigMonsterDeathGroup()
	{
		return As<IEffectConfigMonsterDeathGroupT>();
	}

	public static IEffectConfigBase_UnionUnion FromIEffectConfigMonsterDeathGroup(IEffectConfigMonsterDeathGroupT _ieffectconfigmonsterdeathgroup)
	{
		return new IEffectConfigBase_UnionUnion
		{
			Type = IEffectConfigBase_Union.IEffectConfigMonsterDeathGroup,
			Value = _ieffectconfigmonsterdeathgroup
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEffectConfigBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEffectConfigBase_Union.IEffectConfigBase => IEffectConfigBase.Pack(builder, _o.AsIEffectConfigBase()).Value, 
			IEffectConfigBase_Union.IEffectConfigMonsterDeath => IEffectConfigMonsterDeath.Pack(builder, _o.AsIEffectConfigMonsterDeath()).Value, 
			IEffectConfigBase_Union.IEffectConfigMonsterDeathGroup => IEffectConfigMonsterDeathGroup.Pack(builder, _o.AsIEffectConfigMonsterDeathGroup()).Value, 
			_ => 0, 
		};
	}
}
