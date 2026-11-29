using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TEntityGroupFailureConditionUnion
{
	public TEntityGroupFailureCondition Type { get; set; }

	public object Value { get; set; }

	public TEntityGroupFailureConditionUnion()
	{
		Type = TEntityGroupFailureCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEntityGroupFailureArbitraryStateT AsIEntityGroupFailureArbitraryState()
	{
		return As<IEntityGroupFailureArbitraryStateT>();
	}

	public static TEntityGroupFailureConditionUnion FromIEntityGroupFailureArbitraryState(IEntityGroupFailureArbitraryStateT _ientitygroupfailurearbitrarystate)
	{
		return new TEntityGroupFailureConditionUnion
		{
			Type = TEntityGroupFailureCondition.IEntityGroupFailureArbitraryState,
			Value = _ientitygroupfailurearbitrarystate
		};
	}

	public IEntityGroupFailureSequentialStateT AsIEntityGroupFailureSequentialState()
	{
		return As<IEntityGroupFailureSequentialStateT>();
	}

	public static TEntityGroupFailureConditionUnion FromIEntityGroupFailureSequentialState(IEntityGroupFailureSequentialStateT _ientitygroupfailuresequentialstate)
	{
		return new TEntityGroupFailureConditionUnion
		{
			Type = TEntityGroupFailureCondition.IEntityGroupFailureSequentialState,
			Value = _ientitygroupfailuresequentialstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TEntityGroupFailureConditionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TEntityGroupFailureCondition.IEntityGroupFailureArbitraryState => IEntityGroupFailureArbitraryState.Pack(builder, _o.AsIEntityGroupFailureArbitraryState()).Value, 
			TEntityGroupFailureCondition.IEntityGroupFailureSequentialState => IEntityGroupFailureSequentialState.Pack(builder, _o.AsIEntityGroupFailureSequentialState()).Value, 
			_ => 0, 
		};
	}
}
