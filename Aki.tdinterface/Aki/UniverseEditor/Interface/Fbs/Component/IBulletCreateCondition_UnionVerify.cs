using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IBulletCreateCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBulletCreateCondition_Union)typeId switch
		{
			IBulletCreateCondition_Union.IBulletCreateCondition => IBulletCreateConditionVerify.Verify(verifier, tablePos), 
			IBulletCreateCondition_Union.IOnHitCondition => IOnHitConditionVerify.Verify(verifier, tablePos), 
			IBulletCreateCondition_Union.IOnCollisionCondition => IOnCollisionConditionVerify.Verify(verifier, tablePos), 
			IBulletCreateCondition_Union.IOnMatchingCondition => IOnMatchingConditionVerify.Verify(verifier, tablePos), 
			IBulletCreateCondition_Union.IOnOpenGravityCollisionCondition => IOnOpenGravityCollisionConditionVerify.Verify(verifier, tablePos), 
			IBulletCreateCondition_Union.IOnThrowTriggerTimeCondition => IOnThrowTriggerTimeConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
