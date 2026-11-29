using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TNpcUiInteractOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TNpcUiInteractOption)typeId switch
		{
			TNpcUiInteractOption.INpcUiInteractOnAntiqueShop => INpcUiInteractOnAntiqueShopVerify.Verify(verifier, tablePos), 
			TNpcUiInteractOption.INpcUiInteractOnChengXiaoShanShop => INpcUiInteractOnChengXiaoShanShopVerify.Verify(verifier, tablePos), 
			TNpcUiInteractOption.INpcUiInteractOnDollGrabDelivery => INpcUiInteractOnDollGrabDeliveryVerify.Verify(verifier, tablePos), 
			TNpcUiInteractOption.INpcUiInteractOnGramophone => INpcUiInteractOnGramophoneVerify.Verify(verifier, tablePos), 
			TNpcUiInteractOption.INpcUiInteractOnHandInItem => INpcUiInteractOnHandInItemVerify.Verify(verifier, tablePos), 
			TNpcUiInteractOption.INpcUiInteractOnShop => INpcUiInteractOnShopVerify.Verify(verifier, tablePos), 
			TNpcUiInteractOption.INpcUiInteractOnShopNew => INpcUiInteractOnShopNewVerify.Verify(verifier, tablePos), 
			TNpcUiInteractOption.INpcUiInteractOnSoundBox3 => INpcUiInteractOnSoundBox3Verify.Verify(verifier, tablePos), 
			TNpcUiInteractOption.INpcUiInteractOnSoundBox35 => INpcUiInteractOnSoundBox35Verify.Verify(verifier, tablePos), 
			TNpcUiInteractOption.INpcUiInteractOnSunSpirit => INpcUiInteractOnSunSpiritVerify.Verify(verifier, tablePos), 
			TNpcUiInteractOption.INpcUiInteractOnVillageInfr => INpcUiInteractOnVillageInfrVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
