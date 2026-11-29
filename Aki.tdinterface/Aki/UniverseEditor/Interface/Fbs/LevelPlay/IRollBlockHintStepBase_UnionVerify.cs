using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class IRollBlockHintStepBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRollBlockHintStepBase_Union)typeId switch
		{
			IRollBlockHintStepBase_Union.IRollBlockHintStepBase => IRollBlockHintStepBaseVerify.Verify(verifier, tablePos), 
			IRollBlockHintStepBase_Union.IRollBlockHintStepRoll => IRollBlockHintStepRollVerify.Verify(verifier, tablePos), 
			IRollBlockHintStepBase_Union.IRollBlockHintStepJump => IRollBlockHintStepJumpVerify.Verify(verifier, tablePos), 
			IRollBlockHintStepBase_Union.IRollBlockHintStepOperation => IRollBlockHintStepOperationVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
