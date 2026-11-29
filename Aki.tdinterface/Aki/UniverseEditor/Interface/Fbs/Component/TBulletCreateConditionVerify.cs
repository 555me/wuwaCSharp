using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TBulletCreateConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TBulletCreateCondition)typeId switch
		{
			TBulletCreateCondition.IOnCollisionCondition => IOnCollisionConditionVerify.Verify(verifier, tablePos), 
			TBulletCreateCondition.IOnHitCondition => IOnHitConditionVerify.Verify(verifier, tablePos), 
			TBulletCreateCondition.IOnMatchingCondition => IOnMatchingConditionVerify.Verify(verifier, tablePos), 
			TBulletCreateCondition.IOnOpenGravityCollisionCondition => IOnOpenGravityCollisionConditionVerify.Verify(verifier, tablePos), 
			TBulletCreateCondition.IOnThrowTriggerTimeCondition => IOnThrowTriggerTimeConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
