using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITeleportTransitionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITeleportTransitionType_Union)typeId switch
		{
			ITeleportTransitionType_Union.ITeleportTransitionType => ITeleportTransitionTypeVerify.Verify(verifier, tablePos), 
			ITeleportTransitionType_Union.ITeleportTransitionWithMp4 => ITeleportTransitionWithMp4Verify.Verify(verifier, tablePos), 
			ITeleportTransitionType_Union.ITeleportTransitionWithEffect => ITeleportTransitionWithEffectVerify.Verify(verifier, tablePos), 
			ITeleportTransitionType_Union.ITeleportTransitionWithCenterText => ITeleportTransitionWithCenterTextVerify.Verify(verifier, tablePos), 
			ITeleportTransitionType_Union.ITeleportTransitionWithFadeInScreen => ITeleportTransitionWithFadeInScreenVerify.Verify(verifier, tablePos), 
			ITeleportTransitionType_Union.ITeleportTransitionInDigitalScreen => ITeleportTransitionInDigitalScreenVerify.Verify(verifier, tablePos), 
			ITeleportTransitionType_Union.ITeleportTransitionWithCustomLoading => ITeleportTransitionWithCustomLoadingVerify.Verify(verifier, tablePos), 
			ITeleportTransitionType_Union.ITeleportTransitionWithSpecialCustomLoading => ITeleportTransitionWithSpecialCustomLoadingVerify.Verify(verifier, tablePos), 
			ITeleportTransitionType_Union.ITeleportTransitionWithPlayFlow => ITeleportTransitionWithPlayFlowVerify.Verify(verifier, tablePos), 
			ITeleportTransitionType_Union.ITeleportTransitionWithCustomScreen => ITeleportTransitionWithCustomScreenVerify.Verify(verifier, tablePos), 
			ITeleportTransitionType_Union.ITeleportTransitionInSeamlessType => ITeleportTransitionInSeamlessTypeVerify.Verify(verifier, tablePos), 
			ITeleportTransitionType_Union.ITeleportTransitionWithCharacterDisplay => ITeleportTransitionWithCharacterDisplayVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
