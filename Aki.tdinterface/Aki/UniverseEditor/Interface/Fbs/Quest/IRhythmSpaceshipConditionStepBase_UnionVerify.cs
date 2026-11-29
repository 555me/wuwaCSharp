using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IRhythmSpaceshipConditionStepBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRhythmSpaceshipConditionStepBase_Union)typeId switch
		{
			IRhythmSpaceshipConditionStepBase_Union.IRhythmSpaceshipConditionStepBase => IRhythmSpaceshipConditionStepBaseVerify.Verify(verifier, tablePos), 
			IRhythmSpaceshipConditionStepBase_Union.IRhythmSpaceshipConditionStepInteract => IRhythmSpaceshipConditionStepInteractVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
