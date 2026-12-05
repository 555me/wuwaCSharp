using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITargetGearGroupFailureCondition_UnionUnion
{
	public ITargetGearGroupFailureCondition_Union Type { get; set; }

	public object Value { get; set; }

	public ITargetGearGroupFailureCondition_UnionUnion()
	{
		Type = ITargetGearGroupFailureCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITargetGearGroupFailureConditionT AsITargetGearGroupFailureCondition()
	{
		return As<ITargetGearGroupFailureConditionT>();
	}

	public static ITargetGearGroupFailureCondition_UnionUnion FromITargetGearGroupFailureCondition(ITargetGearGroupFailureConditionT _itargetgeargroupfailurecondition)
	{
		return new ITargetGearGroupFailureCondition_UnionUnion
		{
			Type = ITargetGearGroupFailureCondition_Union.ITargetGearGroupFailureCondition,
			Value = _itargetgeargroupfailurecondition
		};
	}

	public IFailureConditionArbitraryStateT AsIFailureConditionArbitraryState()
	{
		return As<IFailureConditionArbitraryStateT>();
	}

	public static ITargetGearGroupFailureCondition_UnionUnion FromIFailureConditionArbitraryState(IFailureConditionArbitraryStateT _ifailureconditionarbitrarystate)
	{
		return new ITargetGearGroupFailureCondition_UnionUnion
		{
			Type = ITargetGearGroupFailureCondition_Union.IFailureConditionArbitraryState,
			Value = _ifailureconditionarbitrarystate
		};
	}

	public IFailureConditionSequentialStateT AsIFailureConditionSequentialState()
	{
		return As<IFailureConditionSequentialStateT>();
	}

	public static ITargetGearGroupFailureCondition_UnionUnion FromIFailureConditionSequentialState(IFailureConditionSequentialStateT _ifailureconditionsequentialstate)
	{
		return new ITargetGearGroupFailureCondition_UnionUnion
		{
			Type = ITargetGearGroupFailureCondition_Union.IFailureConditionSequentialState,
			Value = _ifailureconditionsequentialstate
		};
	}

	public IFailureConditionHitTargetEntityT AsIFailureConditionHitTargetEntity()
	{
		return As<IFailureConditionHitTargetEntityT>();
	}

	public static ITargetGearGroupFailureCondition_UnionUnion FromIFailureConditionHitTargetEntity(IFailureConditionHitTargetEntityT _ifailureconditionhittargetentity)
	{
		return new ITargetGearGroupFailureCondition_UnionUnion
		{
			Type = ITargetGearGroupFailureCondition_Union.IFailureConditionHitTargetEntity,
			Value = _ifailureconditionhittargetentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITargetGearGroupFailureCondition_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITargetGearGroupFailureCondition_Union.ITargetGearGroupFailureCondition => ITargetGearGroupFailureCondition.Pack(builder, _o.AsITargetGearGroupFailureCondition()).Value, 
			ITargetGearGroupFailureCondition_Union.IFailureConditionArbitraryState => IFailureConditionArbitraryState.Pack(builder, _o.AsIFailureConditionArbitraryState()).Value, 
			ITargetGearGroupFailureCondition_Union.IFailureConditionSequentialState => IFailureConditionSequentialState.Pack(builder, _o.AsIFailureConditionSequentialState()).Value, 
			ITargetGearGroupFailureCondition_Union.IFailureConditionHitTargetEntity => IFailureConditionHitTargetEntity.Pack(builder, _o.AsIFailureConditionHitTargetEntity()).Value, 
			_ => 0, 
		};
	}
}
