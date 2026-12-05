using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBulletCreateCondition_UnionUnion
{
	public IBulletCreateCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IBulletCreateCondition_UnionUnion()
	{
		Type = IBulletCreateCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBulletCreateConditionT AsIBulletCreateCondition()
	{
		return As<IBulletCreateConditionT>();
	}

	public static IBulletCreateCondition_UnionUnion FromIBulletCreateCondition(IBulletCreateConditionT _ibulletcreatecondition)
	{
		return new IBulletCreateCondition_UnionUnion
		{
			Type = IBulletCreateCondition_Union.IBulletCreateCondition,
			Value = _ibulletcreatecondition
		};
	}

	public IOnHitConditionT AsIOnHitCondition()
	{
		return As<IOnHitConditionT>();
	}

	public static IBulletCreateCondition_UnionUnion FromIOnHitCondition(IOnHitConditionT _ionhitcondition)
	{
		return new IBulletCreateCondition_UnionUnion
		{
			Type = IBulletCreateCondition_Union.IOnHitCondition,
			Value = _ionhitcondition
		};
	}

	public IOnCollisionConditionT AsIOnCollisionCondition()
	{
		return As<IOnCollisionConditionT>();
	}

	public static IBulletCreateCondition_UnionUnion FromIOnCollisionCondition(IOnCollisionConditionT _ioncollisioncondition)
	{
		return new IBulletCreateCondition_UnionUnion
		{
			Type = IBulletCreateCondition_Union.IOnCollisionCondition,
			Value = _ioncollisioncondition
		};
	}

	public IOnMatchingConditionT AsIOnMatchingCondition()
	{
		return As<IOnMatchingConditionT>();
	}

	public static IBulletCreateCondition_UnionUnion FromIOnMatchingCondition(IOnMatchingConditionT _ionmatchingcondition)
	{
		return new IBulletCreateCondition_UnionUnion
		{
			Type = IBulletCreateCondition_Union.IOnMatchingCondition,
			Value = _ionmatchingcondition
		};
	}

	public IOnOpenGravityCollisionConditionT AsIOnOpenGravityCollisionCondition()
	{
		return As<IOnOpenGravityCollisionConditionT>();
	}

	public static IBulletCreateCondition_UnionUnion FromIOnOpenGravityCollisionCondition(IOnOpenGravityCollisionConditionT _ionopengravitycollisioncondition)
	{
		return new IBulletCreateCondition_UnionUnion
		{
			Type = IBulletCreateCondition_Union.IOnOpenGravityCollisionCondition,
			Value = _ionopengravitycollisioncondition
		};
	}

	public IOnThrowTriggerTimeConditionT AsIOnThrowTriggerTimeCondition()
	{
		return As<IOnThrowTriggerTimeConditionT>();
	}

	public static IBulletCreateCondition_UnionUnion FromIOnThrowTriggerTimeCondition(IOnThrowTriggerTimeConditionT _ionthrowtriggertimecondition)
	{
		return new IBulletCreateCondition_UnionUnion
		{
			Type = IBulletCreateCondition_Union.IOnThrowTriggerTimeCondition,
			Value = _ionthrowtriggertimecondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, IBulletCreateCondition_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IBulletCreateCondition_Union.IBulletCreateCondition => IBulletCreateCondition.Pack(builder, _o.AsIBulletCreateCondition()).Value, 
			IBulletCreateCondition_Union.IOnHitCondition => IOnHitCondition.Pack(builder, _o.AsIOnHitCondition()).Value, 
			IBulletCreateCondition_Union.IOnCollisionCondition => IOnCollisionCondition.Pack(builder, _o.AsIOnCollisionCondition()).Value, 
			IBulletCreateCondition_Union.IOnMatchingCondition => IOnMatchingCondition.Pack(builder, _o.AsIOnMatchingCondition()).Value, 
			IBulletCreateCondition_Union.IOnOpenGravityCollisionCondition => IOnOpenGravityCollisionCondition.Pack(builder, _o.AsIOnOpenGravityCollisionCondition()).Value, 
			IBulletCreateCondition_Union.IOnThrowTriggerTimeCondition => IOnThrowTriggerTimeCondition.Pack(builder, _o.AsIOnThrowTriggerTimeCondition()).Value, 
			_ => 0, 
		};
	}
}
