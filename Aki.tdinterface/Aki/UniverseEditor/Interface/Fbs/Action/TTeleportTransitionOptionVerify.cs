using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTeleportTransitionOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTeleportTransitionOption)typeId switch
		{
			TTeleportTransitionOption.ITeleportTransitionInDigitalScreen => ITeleportTransitionInDigitalScreenVerify.Verify(verifier, tablePos), 
			TTeleportTransitionOption.ITeleportTransitionInSeamlessType => ITeleportTransitionInSeamlessTypeVerify.Verify(verifier, tablePos), 
			TTeleportTransitionOption.ITeleportTransitionWithCenterText => ITeleportTransitionWithCenterTextVerify.Verify(verifier, tablePos), 
			TTeleportTransitionOption.ITeleportTransitionWithCharacterDisplay => ITeleportTransitionWithCharacterDisplayVerify.Verify(verifier, tablePos), 
			TTeleportTransitionOption.ITeleportTransitionWithCustomLoading => ITeleportTransitionWithCustomLoadingVerify.Verify(verifier, tablePos), 
			TTeleportTransitionOption.ITeleportTransitionWithCustomScreen => ITeleportTransitionWithCustomScreenVerify.Verify(verifier, tablePos), 
			TTeleportTransitionOption.ITeleportTransitionWithEffect => ITeleportTransitionWithEffectVerify.Verify(verifier, tablePos), 
			TTeleportTransitionOption.ITeleportTransitionWithFadeInScreen => ITeleportTransitionWithFadeInScreenVerify.Verify(verifier, tablePos), 
			TTeleportTransitionOption.ITeleportTransitionWithMp4 => ITeleportTransitionWithMp4Verify.Verify(verifier, tablePos), 
			TTeleportTransitionOption.ITeleportTransitionWithPlayFlow => ITeleportTransitionWithPlayFlowVerify.Verify(verifier, tablePos), 
			TTeleportTransitionOption.ITeleportTransitionWithSpecialCustomLoading => ITeleportTransitionWithSpecialCustomLoadingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
