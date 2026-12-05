using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class THitLogicTypeUnion
{
	public THitLogicType Type { get; set; }

	public object Value { get; set; }

	public THitLogicTypeUnion()
	{
		Type = THitLogicType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHitLogicActionByHitTypeT AsIHitLogicActionByHitType()
	{
		return As<IHitLogicActionByHitTypeT>();
	}

	public static THitLogicTypeUnion FromIHitLogicActionByHitType(IHitLogicActionByHitTypeT _ihitlogicactionbyhittype)
	{
		return new THitLogicTypeUnion
		{
			Type = THitLogicType.IHitLogicActionByHitType,
			Value = _ihitlogicactionbyhittype
		};
	}

	public IHitLogicChangeByPartHitT AsIHitLogicChangeByPartHit()
	{
		return As<IHitLogicChangeByPartHitT>();
	}

	public static THitLogicTypeUnion FromIHitLogicChangeByPartHit(IHitLogicChangeByPartHitT _ihitlogicchangebyparthit)
	{
		return new THitLogicTypeUnion
		{
			Type = THitLogicType.IHitLogicChangeByPartHit,
			Value = _ihitlogicchangebyparthit
		};
	}

	public IHitLogicChangeCountDownStateT AsIHitLogicChangeCountDownState()
	{
		return As<IHitLogicChangeCountDownStateT>();
	}

	public static THitLogicTypeUnion FromIHitLogicChangeCountDownState(IHitLogicChangeCountDownStateT _ihitlogicchangecountdownstate)
	{
		return new THitLogicTypeUnion
		{
			Type = THitLogicType.IHitLogicChangeCountDownState,
			Value = _ihitlogicchangecountdownstate
		};
	}

	public IHitLogicChangeLockStateT AsIHitLogicChangeLockState()
	{
		return As<IHitLogicChangeLockStateT>();
	}

	public static THitLogicTypeUnion FromIHitLogicChangeLockState(IHitLogicChangeLockStateT _ihitlogicchangelockstate)
	{
		return new THitLogicTypeUnion
		{
			Type = THitLogicType.IHitLogicChangeLockState,
			Value = _ihitlogicchangelockstate
		};
	}

	public IHitLogicChangeNextAndLockTargetStateT AsIHitLogicChangeNextAndLockTargetState()
	{
		return As<IHitLogicChangeNextAndLockTargetStateT>();
	}

	public static THitLogicTypeUnion FromIHitLogicChangeNextAndLockTargetState(IHitLogicChangeNextAndLockTargetStateT _ihitlogicchangenextandlocktargetstate)
	{
		return new THitLogicTypeUnion
		{
			Type = THitLogicType.IHitLogicChangeNextAndLockTargetState,
			Value = _ihitlogicchangenextandlocktargetstate
		};
	}

	public IHitLogicChangeNextStateT AsIHitLogicChangeNextState()
	{
		return As<IHitLogicChangeNextStateT>();
	}

	public static THitLogicTypeUnion FromIHitLogicChangeNextState(IHitLogicChangeNextStateT _ihitlogicchangenextstate)
	{
		return new THitLogicTypeUnion
		{
			Type = THitLogicType.IHitLogicChangeNextState,
			Value = _ihitlogicchangenextstate
		};
	}

	public IHitLogicChangeTargetStateT AsIHitLogicChangeTargetState()
	{
		return As<IHitLogicChangeTargetStateT>();
	}

	public static THitLogicTypeUnion FromIHitLogicChangeTargetState(IHitLogicChangeTargetStateT _ihitlogicchangetargetstate)
	{
		return new THitLogicTypeUnion
		{
			Type = THitLogicType.IHitLogicChangeTargetState,
			Value = _ihitlogicchangetargetstate
		};
	}

	public static int Pack(FlatBufferBuilder builder, THitLogicTypeUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			THitLogicType.IHitLogicActionByHitType => IHitLogicActionByHitType.Pack(builder, _o.AsIHitLogicActionByHitType()).Value, 
			THitLogicType.IHitLogicChangeByPartHit => IHitLogicChangeByPartHit.Pack(builder, _o.AsIHitLogicChangeByPartHit()).Value, 
			THitLogicType.IHitLogicChangeCountDownState => IHitLogicChangeCountDownState.Pack(builder, _o.AsIHitLogicChangeCountDownState()).Value, 
			THitLogicType.IHitLogicChangeLockState => IHitLogicChangeLockState.Pack(builder, _o.AsIHitLogicChangeLockState()).Value, 
			THitLogicType.IHitLogicChangeNextAndLockTargetState => IHitLogicChangeNextAndLockTargetState.Pack(builder, _o.AsIHitLogicChangeNextAndLockTargetState()).Value, 
			THitLogicType.IHitLogicChangeNextState => IHitLogicChangeNextState.Pack(builder, _o.AsIHitLogicChangeNextState()).Value, 
			THitLogicType.IHitLogicChangeTargetState => IHitLogicChangeTargetState.Pack(builder, _o.AsIHitLogicChangeTargetState()).Value, 
			_ => 0, 
		};
	}
}
