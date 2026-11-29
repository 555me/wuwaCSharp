using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TPerformerAiMoveToConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPerformerAiMoveToConfig)typeId switch
		{
			TPerformerAiMoveToConfig.IPerformerAiMoveToEntity => IPerformerAiMoveToEntityVerify.Verify(verifier, tablePos), 
			TPerformerAiMoveToConfig.IPerformerAiMoveToPlayer => IPerformerAiMoveToPlayerVerify.Verify(verifier, tablePos), 
			TPerformerAiMoveToConfig.IPerformerAiMoveToPosition => IPerformerAiMoveToPositionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
