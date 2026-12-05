using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IFlipperConditionStepBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFlipperConditionStepBase_Union)typeId switch
		{
			IFlipperConditionStepBase_Union.IFlipperConditionStepBase => IFlipperConditionStepBaseVerify.Verify(verifier, tablePos), 
			IFlipperConditionStepBase_Union.IFlipperConditionStepFight => IFlipperConditionStepFightVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
