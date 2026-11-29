using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityGroupFailureCondition_UnionUnion
{
	public IEntityGroupFailureCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IEntityGroupFailureCondition_UnionUnion()
	{
		Type = IEntityGroupFailureCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEntityGroupFailureConditionT AsIEntityGroupFailureCondition()
	{
		return As<IEntityGroupFailureConditionT>();
	}

	public static IEntityGroupFailureCondition_UnionUnion FromIEntityGroupFailureCondition(IEntityGroupFailureConditionT _ientitygroupfailurecondition)
	{
		return new IEntityGroupFailureCondition_UnionUnion
		{
			Type = IEntityGroupFailureCondition_Union.IEntityGroupFailureCondition,
			Value = _ientitygroupfailurecondition
		};
	}

	public IEntityGroupFailureSequentialStateT AsIEntityGroupFailureSequentialState()
	{
		return As<IEntityGroupFailureSequentialStateT>();
	}

	public static IEntityGroupFailureCondition_UnionUnion FromIEntityGroupFailureSequentialState(IEntityGroupFailureSequentialStateT _ientitygroupfailuresequentialstate)
	{
		return new IEntityGroupFailureCondition_UnionUnion
		{
			Type = IEntityGroupFailureCondition_Union.IEntityGroupFailureSequentialState,
			Value = _ientitygroupfailuresequentialstate
		};
	}

	public IEntityGroupFailureArbitraryStateT AsIEntityGroupFailureArbitraryState()
	{
		return As<IEntityGroupFailureArbitraryStateT>();
	}

	public static IEntityGroupFailureCondition_UnionUnion FromIEntityGroupFailureArbitraryState(IEntityGroupFailureArbitraryStateT _ientitygroupfailurearbitrarystate)
	{
		return new IEntityGroupFailureCondition_UnionUnion
		{
			Type = IEntityGroupFailureCondition_Union.IEntityGroupFailureArbitraryState,
			Value = _ientitygroupfailurearbitrarystate
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEntityGroupFailureCondition_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEntityGroupFailureCondition_Union.IEntityGroupFailureCondition => IEntityGroupFailureCondition.Pack(builder, _o.AsIEntityGroupFailureCondition()).Value, 
			IEntityGroupFailureCondition_Union.IEntityGroupFailureSequentialState => IEntityGroupFailureSequentialState.Pack(builder, _o.AsIEntityGroupFailureSequentialState()).Value, 
			IEntityGroupFailureCondition_Union.IEntityGroupFailureArbitraryState => IEntityGroupFailureArbitraryState.Pack(builder, _o.AsIEntityGroupFailureArbitraryState()).Value, 
			_ => 0, 
		};
	}
}
