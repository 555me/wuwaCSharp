using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public static class TSyncBlockContextVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSyncBlockContext)typeId switch
		{
			TSyncBlockContext.ILevelPlaySyncBlockContext => ILevelPlaySyncBlockContextVerify.Verify(verifier, tablePos), 
			TSyncBlockContext.IQuestSyncBlockContext => IQuestSyncBlockContextVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
