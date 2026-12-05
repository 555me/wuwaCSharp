using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITargetGearGroupFailureCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITargetGearGroupFailureCondition_Union)typeId switch
		{
			ITargetGearGroupFailureCondition_Union.ITargetGearGroupFailureCondition => ITargetGearGroupFailureConditionVerify.Verify(verifier, tablePos), 
			ITargetGearGroupFailureCondition_Union.IFailureConditionArbitraryState => IFailureConditionArbitraryStateVerify.Verify(verifier, tablePos), 
			ITargetGearGroupFailureCondition_Union.IFailureConditionSequentialState => IFailureConditionSequentialStateVerify.Verify(verifier, tablePos), 
			ITargetGearGroupFailureCondition_Union.IFailureConditionHitTargetEntity => IFailureConditionHitTargetEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
