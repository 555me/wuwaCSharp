using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPerformerAiMoveConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPerformerAiMoveConfig_Union)typeId switch
		{
			IPerformerAiMoveConfig_Union.IPerformerAiMoveConfig => IPerformerAiMoveConfigVerify.Verify(verifier, tablePos), 
			IPerformerAiMoveConfig_Union.IPerformerAiMoveToPosition => IPerformerAiMoveToPositionVerify.Verify(verifier, tablePos), 
			IPerformerAiMoveConfig_Union.IPerformerAiMoveToEntity => IPerformerAiMoveToEntityVerify.Verify(verifier, tablePos), 
			IPerformerAiMoveConfig_Union.IPerformerAiMoveToPlayer => IPerformerAiMoveToPlayerVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
