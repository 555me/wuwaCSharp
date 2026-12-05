using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class ISyncBlockContext_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISyncBlockContext_Union)typeId switch
		{
			ISyncBlockContext_Union.ISyncBlockContext => ISyncBlockContextVerify.Verify(verifier, tablePos), 
			ISyncBlockContext_Union.ILevelPlaySyncBlockContext => ILevelPlaySyncBlockContextVerify.Verify(verifier, tablePos), 
			ISyncBlockContext_Union.IQuestSyncBlockContext => IQuestSyncBlockContextVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
