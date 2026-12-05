using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TTargetGearGroupFailureConditionUnion
{
	public TTargetGearGroupFailureCondition Type { get; set; }

	public object Value { get; set; }

	public TTargetGearGroupFailureConditionUnion()
	{
		Type = TTargetGearGroupFailureCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFailureConditionArbitraryStateT AsIFailureConditionArbitraryState()
	{
		return As<IFailureConditionArbitraryStateT>();
	}

	public static TTargetGearGroupFailureConditionUnion FromIFailureConditionArbitraryState(IFailureConditionArbitraryStateT _ifailureconditionarbitrarystate)
	{
		return new TTargetGearGroupFailureConditionUnion
		{
			Type = TTargetGearGroupFailureCondition.IFailureConditionArbitraryState,
			Value = _ifailureconditionarbitrarystate
		};
	}

	public IFailureConditionHitTargetEntityT AsIFailureConditionHitTargetEntity()
	{
		return As<IFailureConditionHitTargetEntityT>();
	}

	public static TTargetGearGroupFailureConditionUnion FromIFailureConditionHitTargetEntity(IFailureConditionHitTargetEntityT _ifailureconditionhittargetentity)
	{
		return new TTargetGearGroupFailureConditionUnion
		{
			Type = TTargetGearGroupFailureCondition.IFailureConditionHitTargetEntity,
			Value = _ifailureconditionhittargetentity
		};
	}

	public IFailureConditionSequentialStateT AsIFailureConditionSequentialState()
	{
		return As<IFailureConditionSequentialStateT>();
	}

	public static TTargetGearGroupFailureConditionUnion FromIFailureConditionSequentialState(IFailureConditionSequentialStateT _ifailureconditionsequentialstate)
	{
		return new TTargetGearGroupFailureConditionUnion
		{
			Type = TTargetGearGroupFailureCondition.IFailureConditionSequentialState,
			Value = _ifailureconditionsequentialstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTargetGearGroupFailureConditionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTargetGearGroupFailureCondition.IFailureConditionArbitraryState => IFailureConditionArbitraryState.Pack(builder, _o.AsIFailureConditionArbitraryState()).Value, 
			TTargetGearGroupFailureCondition.IFailureConditionHitTargetEntity => IFailureConditionHitTargetEntity.Pack(builder, _o.AsIFailureConditionHitTargetEntity()).Value, 
			TTargetGearGroupFailureCondition.IFailureConditionSequentialState => IFailureConditionSequentialState.Pack(builder, _o.AsIFailureConditionSequentialState()).Value, 
			_ => 0, 
		};
	}
}
