using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class TAreaConflictSelectorVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAreaConflictSelector)typeId switch
		{
			TAreaConflictSelector.ICustomShapeAreaConflictSelector => ICustomShapeAreaConflictSelectorVerify.Verify(verifier, tablePos), 
			TAreaConflictSelector.ILevelPlayAreaConflictSelector => ILevelPlayAreaConflictSelectorVerify.Verify(verifier, tablePos), 
			TAreaConflictSelector.IQuestAreaConflictSelector => IQuestAreaConflictSelectorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
