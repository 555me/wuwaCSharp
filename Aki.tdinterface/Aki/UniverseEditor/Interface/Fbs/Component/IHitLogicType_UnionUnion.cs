using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitLogicType_UnionUnion
{
	public IHitLogicType_Union Type { get; set; }

	public object Value { get; set; }

	public IHitLogicType_UnionUnion()
	{
		Type = IHitLogicType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHitLogicTypeT AsIHitLogicType()
	{
		return As<IHitLogicTypeT>();
	}

	public static IHitLogicType_UnionUnion FromIHitLogicType(IHitLogicTypeT _ihitlogictype)
	{
		return new IHitLogicType_UnionUnion
		{
			Type = IHitLogicType_Union.IHitLogicType,
			Value = _ihitlogictype
		};
	}

	public IHitLogicChangeNextStateT AsIHitLogicChangeNextState()
	{
		return As<IHitLogicChangeNextStateT>();
	}

	public static IHitLogicType_UnionUnion FromIHitLogicChangeNextState(IHitLogicChangeNextStateT _ihitlogicchangenextstate)
	{
		return new IHitLogicType_UnionUnion
		{
			Type = IHitLogicType_Union.IHitLogicChangeNextState,
			Value = _ihitlogicchangenextstate
		};
	}

	public IHitLogicChangeLockStateT AsIHitLogicChangeLockState()
	{
		return As<IHitLogicChangeLockStateT>();
	}

	public static IHitLogicType_UnionUnion FromIHitLogicChangeLockState(IHitLogicChangeLockStateT _ihitlogicchangelockstate)
	{
		return new IHitLogicType_UnionUnion
		{
			Type = IHitLogicType_Union.IHitLogicChangeLockState,
			Value = _ihitlogicchangelockstate
		};
	}

	public IHitLogicChangeCountDownStateT AsIHitLogicChangeCountDownState()
	{
		return As<IHitLogicChangeCountDownStateT>();
	}

	public static IHitLogicType_UnionUnion FromIHitLogicChangeCountDownState(IHitLogicChangeCountDownStateT _ihitlogicchangecountdownstate)
	{
		return new IHitLogicType_UnionUnion
		{
			Type = IHitLogicType_Union.IHitLogicChangeCountDownState,
			Value = _ihitlogicchangecountdownstate
		};
	}

	public IHitLogicChangeNextAndLockTargetStateT AsIHitLogicChangeNextAndLockTargetState()
	{
		return As<IHitLogicChangeNextAndLockTargetStateT>();
	}

	public static IHitLogicType_UnionUnion FromIHitLogicChangeNextAndLockTargetState(IHitLogicChangeNextAndLockTargetStateT _ihitlogicchangenextandlocktargetstate)
	{
		return new IHitLogicType_UnionUnion
		{
			Type = IHitLogicType_Union.IHitLogicChangeNextAndLockTargetState,
			Value = _ihitlogicchangenextandlocktargetstate
		};
	}

	public IHitLogicChangeTargetStateT AsIHitLogicChangeTargetState()
	{
		return As<IHitLogicChangeTargetStateT>();
	}

	public static IHitLogicType_UnionUnion FromIHitLogicChangeTargetState(IHitLogicChangeTargetStateT _ihitlogicchangetargetstate)
	{
		return new IHitLogicType_UnionUnion
		{
			Type = IHitLogicType_Union.IHitLogicChangeTargetState,
			Value = _ihitlogicchangetargetstate
		};
	}

	public IHitLogicChangeByPartHitT AsIHitLogicChangeByPartHit()
	{
		return As<IHitLogicChangeByPartHitT>();
	}

	public static IHitLogicType_UnionUnion FromIHitLogicChangeByPartHit(IHitLogicChangeByPartHitT _ihitlogicchangebyparthit)
	{
		return new IHitLogicType_UnionUnion
		{
			Type = IHitLogicType_Union.IHitLogicChangeByPartHit,
			Value = _ihitlogicchangebyparthit
		};
	}

	public IHitLogicActionByHitTypeT AsIHitLogicActionByHitType()
	{
		return As<IHitLogicActionByHitTypeT>();
	}

	public static IHitLogicType_UnionUnion FromIHitLogicActionByHitType(IHitLogicActionByHitTypeT _ihitlogicactionbyhittype)
	{
		return new IHitLogicType_UnionUnion
		{
			Type = IHitLogicType_Union.IHitLogicActionByHitType,
			Value = _ihitlogicactionbyhittype
		};
	}

	public static int Pack(FlatBufferBuilder builder, IHitLogicType_UnionUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IHitLogicType_Union.IHitLogicType => IHitLogicType.Pack(builder, _o.AsIHitLogicType()).Value, 
			IHitLogicType_Union.IHitLogicChangeNextState => IHitLogicChangeNextState.Pack(builder, _o.AsIHitLogicChangeNextState()).Value, 
			IHitLogicType_Union.IHitLogicChangeLockState => IHitLogicChangeLockState.Pack(builder, _o.AsIHitLogicChangeLockState()).Value, 
			IHitLogicType_Union.IHitLogicChangeCountDownState => IHitLogicChangeCountDownState.Pack(builder, _o.AsIHitLogicChangeCountDownState()).Value, 
			IHitLogicType_Union.IHitLogicChangeNextAndLockTargetState => IHitLogicChangeNextAndLockTargetState.Pack(builder, _o.AsIHitLogicChangeNextAndLockTargetState()).Value, 
			IHitLogicType_Union.IHitLogicChangeTargetState => IHitLogicChangeTargetState.Pack(builder, _o.AsIHitLogicChangeTargetState()).Value, 
			IHitLogicType_Union.IHitLogicChangeByPartHit => IHitLogicChangeByPartHit.Pack(builder, _o.AsIHitLogicChangeByPartHit()).Value, 
			IHitLogicType_Union.IHitLogicActionByHitType => IHitLogicActionByHitType.Pack(builder, _o.AsIHitLogicActionByHitType()).Value, 
			_ => 0, 
		};
	}
}
