using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TPasserbyNpcSpawnUnion
{
	public TPasserbyNpcSpawn Type { get; set; }

	public object Value { get; set; }

	public TPasserbyNpcSpawnUnion()
	{
		Type = TPasserbyNpcSpawn.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPasserbyNpcFixIntervalSpawnT AsIPasserbyNpcFixIntervalSpawn()
	{
		return As<IPasserbyNpcFixIntervalSpawnT>();
	}

	public static TPasserbyNpcSpawnUnion FromIPasserbyNpcFixIntervalSpawn(IPasserbyNpcFixIntervalSpawnT _ipasserbynpcfixintervalspawn)
	{
		return new TPasserbyNpcSpawnUnion
		{
			Type = TPasserbyNpcSpawn.IPasserbyNpcFixIntervalSpawn,
			Value = _ipasserbynpcfixintervalspawn
		};
	}

	public IPasserbyNpcOnceOnConditionMetSpawnT AsIPasserbyNpcOnceOnConditionMetSpawn()
	{
		return As<IPasserbyNpcOnceOnConditionMetSpawnT>();
	}

	public static TPasserbyNpcSpawnUnion FromIPasserbyNpcOnceOnConditionMetSpawn(IPasserbyNpcOnceOnConditionMetSpawnT _ipasserbynpconceonconditionmetspawn)
	{
		return new TPasserbyNpcSpawnUnion
		{
			Type = TPasserbyNpcSpawn.IPasserbyNpcOnceOnConditionMetSpawn,
			Value = _ipasserbynpconceonconditionmetspawn
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPasserbyNpcSpawnUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPasserbyNpcSpawn.IPasserbyNpcFixIntervalSpawn => IPasserbyNpcFixIntervalSpawn.Pack(builder, _o.AsIPasserbyNpcFixIntervalSpawn()).Value, 
			TPasserbyNpcSpawn.IPasserbyNpcOnceOnConditionMetSpawn => IPasserbyNpcOnceOnConditionMetSpawn.Pack(builder, _o.AsIPasserbyNpcOnceOnConditionMetSpawn()).Value, 
			_ => 0, 
		};
	}
}
