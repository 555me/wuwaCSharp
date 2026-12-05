using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TBulletCreateConditionUnion
{
	public TBulletCreateCondition Type { get; set; }

	public object Value { get; set; }

	public TBulletCreateConditionUnion()
	{
		Type = TBulletCreateCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IOnCollisionConditionT AsIOnCollisionCondition()
	{
		return As<IOnCollisionConditionT>();
	}

	public static TBulletCreateConditionUnion FromIOnCollisionCondition(IOnCollisionConditionT _ioncollisioncondition)
	{
		return new TBulletCreateConditionUnion
		{
			Type = TBulletCreateCondition.IOnCollisionCondition,
			Value = _ioncollisioncondition
		};
	}

	public IOnHitConditionT AsIOnHitCondition()
	{
		return As<IOnHitConditionT>();
	}

	public static TBulletCreateConditionUnion FromIOnHitCondition(IOnHitConditionT _ionhitcondition)
	{
		return new TBulletCreateConditionUnion
		{
			Type = TBulletCreateCondition.IOnHitCondition,
			Value = _ionhitcondition
		};
	}

	public IOnMatchingConditionT AsIOnMatchingCondition()
	{
		return As<IOnMatchingConditionT>();
	}

	public static TBulletCreateConditionUnion FromIOnMatchingCondition(IOnMatchingConditionT _ionmatchingcondition)
	{
		return new TBulletCreateConditionUnion
		{
			Type = TBulletCreateCondition.IOnMatchingCondition,
			Value = _ionmatchingcondition
		};
	}

	public IOnOpenGravityCollisionConditionT AsIOnOpenGravityCollisionCondition()
	{
		return As<IOnOpenGravityCollisionConditionT>();
	}

	public static TBulletCreateConditionUnion FromIOnOpenGravityCollisionCondition(IOnOpenGravityCollisionConditionT _ionopengravitycollisioncondition)
	{
		return new TBulletCreateConditionUnion
		{
			Type = TBulletCreateCondition.IOnOpenGravityCollisionCondition,
			Value = _ionopengravitycollisioncondition
		};
	}

	public IOnThrowTriggerTimeConditionT AsIOnThrowTriggerTimeCondition()
	{
		return As<IOnThrowTriggerTimeConditionT>();
	}

	public static TBulletCreateConditionUnion FromIOnThrowTriggerTimeCondition(IOnThrowTriggerTimeConditionT _ionthrowtriggertimecondition)
	{
		return new TBulletCreateConditionUnion
		{
			Type = TBulletCreateCondition.IOnThrowTriggerTimeCondition,
			Value = _ionthrowtriggertimecondition
		};
	}

	public static int Pack(FlatBufferBuilder builder, TBulletCreateConditionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TBulletCreateCondition.IOnCollisionCondition => IOnCollisionCondition.Pack(builder, _o.AsIOnCollisionCondition()).Value, 
			TBulletCreateCondition.IOnHitCondition => IOnHitCondition.Pack(builder, _o.AsIOnHitCondition()).Value, 
			TBulletCreateCondition.IOnMatchingCondition => IOnMatchingCondition.Pack(builder, _o.AsIOnMatchingCondition()).Value, 
			TBulletCreateCondition.IOnOpenGravityCollisionCondition => IOnOpenGravityCollisionCondition.Pack(builder, _o.AsIOnOpenGravityCollisionCondition()).Value, 
			TBulletCreateCondition.IOnThrowTriggerTimeCondition => IOnThrowTriggerTimeCondition.Pack(builder, _o.AsIOnThrowTriggerTimeCondition()).Value, 
			_ => 0, 
		};
	}
}
