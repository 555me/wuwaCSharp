using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TLevelSequenceTransitionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLevelSequenceTransition)typeId switch
		{
			TLevelSequenceTransition.ICameraTransition => ICameraTransitionVerify.Verify(verifier, tablePos), 
			TLevelSequenceTransition.IMaskTransition => IMaskTransitionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
