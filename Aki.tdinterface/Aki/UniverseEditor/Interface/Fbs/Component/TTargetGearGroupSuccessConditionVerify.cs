using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TTargetGearGroupSuccessConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTargetGearGroupSuccessCondition)typeId switch
		{
			TTargetGearGroupSuccessCondition.ISuccessConditionCountDownState => ISuccessConditionCountDownStateVerify.Verify(verifier, tablePos), 
			TTargetGearGroupSuccessCondition.ISuccessConditionSameArbitraryState => ISuccessConditionSameArbitraryStateVerify.Verify(verifier, tablePos), 
			TTargetGearGroupSuccessCondition.ISuccessConditionSameSpecificState => ISuccessConditionSameSpecificStateVerify.Verify(verifier, tablePos), 
			TTargetGearGroupSuccessCondition.ISuccessConditionSpecificTargetState => ISuccessConditionSpecificTargetStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
