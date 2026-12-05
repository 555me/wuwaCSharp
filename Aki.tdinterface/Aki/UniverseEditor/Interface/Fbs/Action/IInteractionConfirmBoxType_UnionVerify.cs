using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IInteractionConfirmBoxType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInteractionConfirmBoxType_Union)typeId switch
		{
			IInteractionConfirmBoxType_Union.IInteractionConfirmBoxType => IInteractionConfirmBoxTypeVerify.Verify(verifier, tablePos), 
			IInteractionConfirmBoxType_Union.ICommonConfirmBox => ICommonConfirmBoxVerify.Verify(verifier, tablePos), 
			IInteractionConfirmBoxType_Union.IHonamiStoryCorruptedChestConfirmBox => IHonamiStoryCorruptedChestConfirmBoxVerify.Verify(verifier, tablePos), 
			IInteractionConfirmBoxType_Union.IHonamiStoryEvacuateConfirmBox => IHonamiStoryEvacuateConfirmBoxVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
