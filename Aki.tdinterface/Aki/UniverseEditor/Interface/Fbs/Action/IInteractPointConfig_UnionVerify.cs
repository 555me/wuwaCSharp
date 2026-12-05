using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IInteractPointConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInteractPointConfig_Union)typeId switch
		{
			IInteractPointConfig_Union.IInteractPointConfig => IInteractPointConfigVerify.Verify(verifier, tablePos), 
			IInteractPointConfig_Union.ISequenceUnlockPoints => ISequenceUnlockPointsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
