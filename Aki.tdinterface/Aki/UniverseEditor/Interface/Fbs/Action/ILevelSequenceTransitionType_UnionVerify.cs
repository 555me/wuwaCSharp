using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ILevelSequenceTransitionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILevelSequenceTransitionType_Union)typeId switch
		{
			ILevelSequenceTransitionType_Union.ILevelSequenceTransitionType => ILevelSequenceTransitionTypeVerify.Verify(verifier, tablePos), 
			ILevelSequenceTransitionType_Union.ICameraTransition => ICameraTransitionVerify.Verify(verifier, tablePos), 
			ILevelSequenceTransitionType_Union.IMaskTransition => IMaskTransitionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
