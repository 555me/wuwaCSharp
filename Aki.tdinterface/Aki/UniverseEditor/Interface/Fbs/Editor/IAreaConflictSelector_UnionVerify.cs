using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class IAreaConflictSelector_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAreaConflictSelector_Union)typeId switch
		{
			IAreaConflictSelector_Union.IAreaConflictSelector => IAreaConflictSelectorVerify.Verify(verifier, tablePos), 
			IAreaConflictSelector_Union.IQuestAreaConflictSelector => IQuestAreaConflictSelectorVerify.Verify(verifier, tablePos), 
			IAreaConflictSelector_Union.ILevelPlayAreaConflictSelector => ILevelPlayAreaConflictSelectorVerify.Verify(verifier, tablePos), 
			IAreaConflictSelector_Union.ICustomShapeAreaConflictSelector => ICustomShapeAreaConflictSelectorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
