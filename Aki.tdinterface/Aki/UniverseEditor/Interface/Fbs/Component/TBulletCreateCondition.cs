namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum TBulletCreateCondition : byte
{
	NONE,
	IOnCollisionCondition,
	IOnHitCondition,
	IOnMatchingCondition,
	IOnOpenGravityCollisionCondition,
	IOnThrowTriggerTimeCondition
}
