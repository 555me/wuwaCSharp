using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITargetGearGroupSuccessContdion_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITargetGearGroupSuccessContdion_Union)typeId switch
		{
			ITargetGearGroupSuccessContdion_Union.ITargetGearGroupSuccessContdion => ITargetGearGroupSuccessContdionVerify.Verify(verifier, tablePos), 
			ITargetGearGroupSuccessContdion_Union.ISuccessConditionSameSpecificState => ISuccessConditionSameSpecificStateVerify.Verify(verifier, tablePos), 
			ITargetGearGroupSuccessContdion_Union.ISuccessConditionSameArbitraryState => ISuccessConditionSameArbitraryStateVerify.Verify(verifier, tablePos), 
			ITargetGearGroupSuccessContdion_Union.ISuccessConditionCountDownState => ISuccessConditionCountDownStateVerify.Verify(verifier, tablePos), 
			ITargetGearGroupSuccessContdion_Union.ISuccessConditionSpecificTargetState => ISuccessConditionSpecificTargetStateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
