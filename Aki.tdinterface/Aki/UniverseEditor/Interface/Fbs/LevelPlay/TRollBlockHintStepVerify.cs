using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TRollBlockHintStepVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TRollBlockHintStep)typeId switch
		{
			TRollBlockHintStep.IRollBlockHintStepJump => IRollBlockHintStepJumpVerify.Verify(verifier, tablePos), 
			TRollBlockHintStep.IRollBlockHintStepOperation => IRollBlockHintStepOperationVerify.Verify(verifier, tablePos), 
			TRollBlockHintStep.IRollBlockHintStepRoll => IRollBlockHintStepRollVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
