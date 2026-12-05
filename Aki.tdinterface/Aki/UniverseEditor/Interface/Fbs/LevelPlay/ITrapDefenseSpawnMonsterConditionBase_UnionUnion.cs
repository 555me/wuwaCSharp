using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITrapDefenseSpawnMonsterConditionBase_UnionUnion
{
	public ITrapDefenseSpawnMonsterConditionBase_Union Type { get; set; }

	public object Value { get; set; }

	public ITrapDefenseSpawnMonsterConditionBase_UnionUnion()
	{
		Type = ITrapDefenseSpawnMonsterConditionBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrapDefenseSpawnMonsterConditionBaseT AsITrapDefenseSpawnMonsterConditionBase()
	{
		return As<ITrapDefenseSpawnMonsterConditionBaseT>();
	}

	public static ITrapDefenseSpawnMonsterConditionBase_UnionUnion FromITrapDefenseSpawnMonsterConditionBase(ITrapDefenseSpawnMonsterConditionBaseT _itrapdefensespawnmonsterconditionbase)
	{
		return new ITrapDefenseSpawnMonsterConditionBase_UnionUnion
		{
			Type = ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionBase,
			Value = _itrapdefensespawnmonsterconditionbase
		};
	}

	public ITrapDefenseSpawnMonsterConditionCompletedT AsITrapDefenseSpawnMonsterConditionCompleted()
	{
		return As<ITrapDefenseSpawnMonsterConditionCompletedT>();
	}

	public static ITrapDefenseSpawnMonsterConditionBase_UnionUnion FromITrapDefenseSpawnMonsterConditionCompleted(ITrapDefenseSpawnMonsterConditionCompletedT _itrapdefensespawnmonsterconditioncompleted)
	{
		return new ITrapDefenseSpawnMonsterConditionBase_UnionUnion
		{
			Type = ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionCompleted,
			Value = _itrapdefensespawnmonsterconditioncompleted
		};
	}

	public ITrapDefenseSpawnMonsterConditionOpenT AsITrapDefenseSpawnMonsterConditionOpen()
	{
		return As<ITrapDefenseSpawnMonsterConditionOpenT>();
	}

	public static ITrapDefenseSpawnMonsterConditionBase_UnionUnion FromITrapDefenseSpawnMonsterConditionOpen(ITrapDefenseSpawnMonsterConditionOpenT _itrapdefensespawnmonsterconditionopen)
	{
		return new ITrapDefenseSpawnMonsterConditionBase_UnionUnion
		{
			Type = ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionOpen,
			Value = _itrapdefensespawnmonsterconditionopen
		};
	}

	public ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionT AsITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion()
	{
		return As<ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionT>();
	}

	public static ITrapDefenseSpawnMonsterConditionBase_UnionUnion FromITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion(ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionT _itrapdefensespawnmonsterconditionallopenediscompletion)
	{
		return new ITrapDefenseSpawnMonsterConditionBase_UnionUnion
		{
			Type = ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion,
			Value = _itrapdefensespawnmonsterconditionallopenediscompletion
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITrapDefenseSpawnMonsterConditionBase_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionBase => ITrapDefenseSpawnMonsterConditionBase.Pack(builder, _o.AsITrapDefenseSpawnMonsterConditionBase()).Value, 
			ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionCompleted => ITrapDefenseSpawnMonsterConditionCompleted.Pack(builder, _o.AsITrapDefenseSpawnMonsterConditionCompleted()).Value, 
			ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionOpen => ITrapDefenseSpawnMonsterConditionOpen.Pack(builder, _o.AsITrapDefenseSpawnMonsterConditionOpen()).Value, 
			ITrapDefenseSpawnMonsterConditionBase_Union.ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion => ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion.Pack(builder, _o.AsITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion()).Value, 
			_ => 0, 
		};
	}
}
