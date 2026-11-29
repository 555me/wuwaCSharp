using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPasserbyNpcSpawnBase_UnionUnion
{
	public IPasserbyNpcSpawnBase_Union Type { get; set; }

	public object Value { get; set; }

	public IPasserbyNpcSpawnBase_UnionUnion()
	{
		Type = IPasserbyNpcSpawnBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPasserbyNpcSpawnBaseT AsIPasserbyNpcSpawnBase()
	{
		return As<IPasserbyNpcSpawnBaseT>();
	}

	public static IPasserbyNpcSpawnBase_UnionUnion FromIPasserbyNpcSpawnBase(IPasserbyNpcSpawnBaseT _ipasserbynpcspawnbase)
	{
		return new IPasserbyNpcSpawnBase_UnionUnion
		{
			Type = IPasserbyNpcSpawnBase_Union.IPasserbyNpcSpawnBase,
			Value = _ipasserbynpcspawnbase
		};
	}

	public IPasserbyNpcFixIntervalSpawnT AsIPasserbyNpcFixIntervalSpawn()
	{
		return As<IPasserbyNpcFixIntervalSpawnT>();
	}

	public static IPasserbyNpcSpawnBase_UnionUnion FromIPasserbyNpcFixIntervalSpawn(IPasserbyNpcFixIntervalSpawnT _ipasserbynpcfixintervalspawn)
	{
		return new IPasserbyNpcSpawnBase_UnionUnion
		{
			Type = IPasserbyNpcSpawnBase_Union.IPasserbyNpcFixIntervalSpawn,
			Value = _ipasserbynpcfixintervalspawn
		};
	}

	public IPasserbyNpcOnceOnConditionMetSpawnT AsIPasserbyNpcOnceOnConditionMetSpawn()
	{
		return As<IPasserbyNpcOnceOnConditionMetSpawnT>();
	}

	public static IPasserbyNpcSpawnBase_UnionUnion FromIPasserbyNpcOnceOnConditionMetSpawn(IPasserbyNpcOnceOnConditionMetSpawnT _ipasserbynpconceonconditionmetspawn)
	{
		return new IPasserbyNpcSpawnBase_UnionUnion
		{
			Type = IPasserbyNpcSpawnBase_Union.IPasserbyNpcOnceOnConditionMetSpawn,
			Value = _ipasserbynpconceonconditionmetspawn
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPasserbyNpcSpawnBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPasserbyNpcSpawnBase_Union.IPasserbyNpcSpawnBase => IPasserbyNpcSpawnBase.Pack(builder, _o.AsIPasserbyNpcSpawnBase()).Value, 
			IPasserbyNpcSpawnBase_Union.IPasserbyNpcFixIntervalSpawn => IPasserbyNpcFixIntervalSpawn.Pack(builder, _o.AsIPasserbyNpcFixIntervalSpawn()).Value, 
			IPasserbyNpcSpawnBase_Union.IPasserbyNpcOnceOnConditionMetSpawn => IPasserbyNpcOnceOnConditionMetSpawn.Pack(builder, _o.AsIPasserbyNpcOnceOnConditionMetSpawn()).Value, 
			_ => 0, 
		};
	}
}
