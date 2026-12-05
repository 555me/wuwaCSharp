namespace Aki.UniverseEditor.Interface.Fbs.Component;

public enum IBulletCreateCondition_Union : byte
{
	NONE,
	IBulletCreateCondition,
	IOnHitCondition,
	IOnCollisionCondition,
	IOnMatchingCondition,
	IOnOpenGravityCollisionCondition,
	IOnThrowTriggerTimeCondition
}
