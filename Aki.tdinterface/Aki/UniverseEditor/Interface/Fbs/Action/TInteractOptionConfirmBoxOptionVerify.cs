using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TInteractOptionConfirmBoxOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInteractOptionConfirmBoxOption)typeId switch
		{
			TInteractOptionConfirmBoxOption.ICommonConfirmBox => ICommonConfirmBoxVerify.Verify(verifier, tablePos), 
			TInteractOptionConfirmBoxOption.IHonamiStoryCorruptedChestConfirmBox => IHonamiStoryCorruptedChestConfirmBoxVerify.Verify(verifier, tablePos), 
			TInteractOptionConfirmBoxOption.IHonamiStoryEvacuateConfirmBox => IHonamiStoryEvacuateConfirmBoxVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
