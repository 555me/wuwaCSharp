using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TTargetGearGroupSuccessConditionUnion
{
	public TTargetGearGroupSuccessCondition Type { get; set; }

	public object Value { get; set; }

	public TTargetGearGroupSuccessConditionUnion()
	{
		Type = TTargetGearGroupSuccessCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISuccessConditionCountDownStateT AsISuccessConditionCountDownState()
	{
		return As<ISuccessConditionCountDownStateT>();
	}

	public static TTargetGearGroupSuccessConditionUnion FromISuccessConditionCountDownState(ISuccessConditionCountDownStateT _isuccessconditioncountdownstate)
	{
		return new TTargetGearGroupSuccessConditionUnion
		{
			Type = TTargetGearGroupSuccessCondition.ISuccessConditionCountDownState,
			Value = _isuccessconditioncountdownstate
		};
	}

	public ISuccessConditionSameArbitraryStateT AsISuccessConditionSameArbitraryState()
	{
		return As<ISuccessConditionSameArbitraryStateT>();
	}

	public static TTargetGearGroupSuccessConditionUnion FromISuccessConditionSameArbitraryState(ISuccessConditionSameArbitraryStateT _isuccessconditionsamearbitrarystate)
	{
		return new TTargetGearGroupSuccessConditionUnion
		{
			Type = TTargetGearGroupSuccessCondition.ISuccessConditionSameArbitraryState,
			Value = _isuccessconditionsamearbitrarystate
		};
	}

	public ISuccessConditionSameSpecificStateT AsISuccessConditionSameSpecificState()
	{
		return As<ISuccessConditionSameSpecificStateT>();
	}

	public static TTargetGearGroupSuccessConditionUnion FromISuccessConditionSameSpecificState(ISuccessConditionSameSpecificStateT _isuccessconditionsamespecificstate)
	{
		return new TTargetGearGroupSuccessConditionUnion
		{
			Type = TTargetGearGroupSuccessCondition.ISuccessConditionSameSpecificState,
			Value = _isuccessconditionsamespecificstate
		};
	}

	public ISuccessConditionSpecificTargetStateT AsISuccessConditionSpecificTargetState()
	{
		return As<ISuccessConditionSpecificTargetStateT>();
	}

	public static TTargetGearGroupSuccessConditionUnion FromISuccessConditionSpecificTargetState(ISuccessConditionSpecificTargetStateT _isuccessconditionspecifictargetstate)
	{
		return new TTargetGearGroupSuccessConditionUnion
		{
			Type = TTargetGearGroupSuccessCondition.ISuccessConditionSpecificTargetState,
			Value = _isuccessconditionspecifictargetstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTargetGearGroupSuccessConditionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTargetGearGroupSuccessCondition.ISuccessConditionCountDownState => ISuccessConditionCountDownState.Pack(builder, _o.AsISuccessConditionCountDownState()).Value, 
			TTargetGearGroupSuccessCondition.ISuccessConditionSameArbitraryState => ISuccessConditionSameArbitraryState.Pack(builder, _o.AsISuccessConditionSameArbitraryState()).Value, 
			TTargetGearGroupSuccessCondition.ISuccessConditionSameSpecificState => ISuccessConditionSameSpecificState.Pack(builder, _o.AsISuccessConditionSameSpecificState()).Value, 
			TTargetGearGroupSuccessCondition.ISuccessConditionSpecificTargetState => ISuccessConditionSpecificTargetState.Pack(builder, _o.AsISuccessConditionSpecificTargetState()).Value, 
			_ => 0, 
		};
	}
}
