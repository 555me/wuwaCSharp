using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TTargetGearGroupFailureConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTargetGearGroupFailureCondition)typeId switch
		{
			TTargetGearGroupFailureCondition.IFailureConditionArbitraryState => IFailureConditionArbitraryStateVerify.Verify(verifier, tablePos), 
			TTargetGearGroupFailureCondition.IFailureConditionHitTargetEntity => IFailureConditionHitTargetEntityVerify.Verify(verifier, tablePos), 
			TTargetGearGroupFailureCondition.IFailureConditionSequentialState => IFailureConditionSequentialStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
