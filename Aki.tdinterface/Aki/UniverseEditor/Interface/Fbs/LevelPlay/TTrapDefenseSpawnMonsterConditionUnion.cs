using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class TTrapDefenseSpawnMonsterConditionUnion
{
	public TTrapDefenseSpawnMonsterCondition Type { get; set; }

	public object Value { get; set; }

	public TTrapDefenseSpawnMonsterConditionUnion()
	{
		Type = TTrapDefenseSpawnMonsterCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionT AsITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion()
	{
		return As<ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionT>();
	}

	public static TTrapDefenseSpawnMonsterConditionUnion FromITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion(ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletionT _itrapdefensespawnmonsterconditionallopenediscompletion)
	{
		return new TTrapDefenseSpawnMonsterConditionUnion
		{
			Type = TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion,
			Value = _itrapdefensespawnmonsterconditionallopenediscompletion
		};
	}

	public ITrapDefenseSpawnMonsterConditionCompletedT AsITrapDefenseSpawnMonsterConditionCompleted()
	{
		return As<ITrapDefenseSpawnMonsterConditionCompletedT>();
	}

	public static TTrapDefenseSpawnMonsterConditionUnion FromITrapDefenseSpawnMonsterConditionCompleted(ITrapDefenseSpawnMonsterConditionCompletedT _itrapdefensespawnmonsterconditioncompleted)
	{
		return new TTrapDefenseSpawnMonsterConditionUnion
		{
			Type = TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionCompleted,
			Value = _itrapdefensespawnmonsterconditioncompleted
		};
	}

	public ITrapDefenseSpawnMonsterConditionOpenT AsITrapDefenseSpawnMonsterConditionOpen()
	{
		return As<ITrapDefenseSpawnMonsterConditionOpenT>();
	}

	public static TTrapDefenseSpawnMonsterConditionUnion FromITrapDefenseSpawnMonsterConditionOpen(ITrapDefenseSpawnMonsterConditionOpenT _itrapdefensespawnmonsterconditionopen)
	{
		return new TTrapDefenseSpawnMonsterConditionUnion
		{
			Type = TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionOpen,
			Value = _itrapdefensespawnmonsterconditionopen
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTrapDefenseSpawnMonsterConditionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion => ITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion.Pack(builder, _o.AsITrapDefenseSpawnMonsterConditionAllOpenedIsCompletion()).Value, 
			TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionCompleted => ITrapDefenseSpawnMonsterConditionCompleted.Pack(builder, _o.AsITrapDefenseSpawnMonsterConditionCompleted()).Value, 
			TTrapDefenseSpawnMonsterCondition.ITrapDefenseSpawnMonsterConditionOpen => ITrapDefenseSpawnMonsterConditionOpen.Pack(builder, _o.AsITrapDefenseSpawnMonsterConditionOpen()).Value, 
			_ => 0, 
		};
	}
}
