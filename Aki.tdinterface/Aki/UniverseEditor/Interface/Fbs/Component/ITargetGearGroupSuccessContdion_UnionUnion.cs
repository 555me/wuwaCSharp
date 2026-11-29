using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITargetGearGroupSuccessContdion_UnionUnion
{
	public ITargetGearGroupSuccessContdion_Union Type { get; set; }

	public object Value { get; set; }

	public ITargetGearGroupSuccessContdion_UnionUnion()
	{
		Type = ITargetGearGroupSuccessContdion_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITargetGearGroupSuccessContdionT AsITargetGearGroupSuccessContdion()
	{
		return As<ITargetGearGroupSuccessContdionT>();
	}

	public static ITargetGearGroupSuccessContdion_UnionUnion FromITargetGearGroupSuccessContdion(ITargetGearGroupSuccessContdionT _itargetgeargroupsuccesscontdion)
	{
		return new ITargetGearGroupSuccessContdion_UnionUnion
		{
			Type = ITargetGearGroupSuccessContdion_Union.ITargetGearGroupSuccessContdion,
			Value = _itargetgeargroupsuccesscontdion
		};
	}

	public ISuccessConditionSameSpecificStateT AsISuccessConditionSameSpecificState()
	{
		return As<ISuccessConditionSameSpecificStateT>();
	}

	public static ITargetGearGroupSuccessContdion_UnionUnion FromISuccessConditionSameSpecificState(ISuccessConditionSameSpecificStateT _isuccessconditionsamespecificstate)
	{
		return new ITargetGearGroupSuccessContdion_UnionUnion
		{
			Type = ITargetGearGroupSuccessContdion_Union.ISuccessConditionSameSpecificState,
			Value = _isuccessconditionsamespecificstate
		};
	}

	public ISuccessConditionSameArbitraryStateT AsISuccessConditionSameArbitraryState()
	{
		return As<ISuccessConditionSameArbitraryStateT>();
	}

	public static ITargetGearGroupSuccessContdion_UnionUnion FromISuccessConditionSameArbitraryState(ISuccessConditionSameArbitraryStateT _isuccessconditionsamearbitrarystate)
	{
		return new ITargetGearGroupSuccessContdion_UnionUnion
		{
			Type = ITargetGearGroupSuccessContdion_Union.ISuccessConditionSameArbitraryState,
			Value = _isuccessconditionsamearbitrarystate
		};
	}

	public ISuccessConditionCountDownStateT AsISuccessConditionCountDownState()
	{
		return As<ISuccessConditionCountDownStateT>();
	}

	public static ITargetGearGroupSuccessContdion_UnionUnion FromISuccessConditionCountDownState(ISuccessConditionCountDownStateT _isuccessconditioncountdownstate)
	{
		return new ITargetGearGroupSuccessContdion_UnionUnion
		{
			Type = ITargetGearGroupSuccessContdion_Union.ISuccessConditionCountDownState,
			Value = _isuccessconditioncountdownstate
		};
	}

	public ISuccessConditionSpecificTargetStateT AsISuccessConditionSpecificTargetState()
	{
		return As<ISuccessConditionSpecificTargetStateT>();
	}

	public static ITargetGearGroupSuccessContdion_UnionUnion FromISuccessConditionSpecificTargetState(ISuccessConditionSpecificTargetStateT _isuccessconditionspecifictargetstate)
	{
		return new ITargetGearGroupSuccessContdion_UnionUnion
		{
			Type = ITargetGearGroupSuccessContdion_Union.ISuccessConditionSpecificTargetState,
			Value = _isuccessconditionspecifictargetstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITargetGearGroupSuccessContdion_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITargetGearGroupSuccessContdion_Union.ITargetGearGroupSuccessContdion => ITargetGearGroupSuccessContdion.Pack(builder, _o.AsITargetGearGroupSuccessContdion()).Value, 
			ITargetGearGroupSuccessContdion_Union.ISuccessConditionSameSpecificState => ISuccessConditionSameSpecificState.Pack(builder, _o.AsISuccessConditionSameSpecificState()).Value, 
			ITargetGearGroupSuccessContdion_Union.ISuccessConditionSameArbitraryState => ISuccessConditionSameArbitraryState.Pack(builder, _o.AsISuccessConditionSameArbitraryState()).Value, 
			ITargetGearGroupSuccessContdion_Union.ISuccessConditionCountDownState => ISuccessConditionCountDownState.Pack(builder, _o.AsISuccessConditionCountDownState()).Value, 
			ITargetGearGroupSuccessContdion_Union.ISuccessConditionSpecificTargetState => ISuccessConditionSpecificTargetState.Pack(builder, _o.AsISuccessConditionSpecificTargetState()).Value, 
			_ => 0, 
		};
	}
}
