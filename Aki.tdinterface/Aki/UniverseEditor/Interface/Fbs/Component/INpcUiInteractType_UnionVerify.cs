using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class INpcUiInteractType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INpcUiInteractType_Union)typeId switch
		{
			INpcUiInteractType_Union.INpcUiInteractType => INpcUiInteractTypeVerify.Verify(verifier, tablePos), 
			INpcUiInteractType_Union.INpcUiInteractOnHandInItem => INpcUiInteractOnHandInItemVerify.Verify(verifier, tablePos), 
			INpcUiInteractType_Union.INpcUiInteractOnShop => INpcUiInteractOnShopVerify.Verify(verifier, tablePos), 
			INpcUiInteractType_Union.INpcUiInteractOnAntiqueShop => INpcUiInteractOnAntiqueShopVerify.Verify(verifier, tablePos), 
			INpcUiInteractType_Union.INpcUiInteractOnChengXiaoShanShop => INpcUiInteractOnChengXiaoShanShopVerify.Verify(verifier, tablePos), 
			INpcUiInteractType_Union.INpcUiInteractOnGramophone => INpcUiInteractOnGramophoneVerify.Verify(verifier, tablePos), 
			INpcUiInteractType_Union.INpcUiInteractOnSoundBox3 => INpcUiInteractOnSoundBox3Verify.Verify(verifier, tablePos), 
			INpcUiInteractType_Union.INpcUiInteractOnSunSpirit => INpcUiInteractOnSunSpiritVerify.Verify(verifier, tablePos), 
			INpcUiInteractType_Union.INpcUiInteractOnShopNew => INpcUiInteractOnShopNewVerify.Verify(verifier, tablePos), 
			INpcUiInteractType_Union.INpcUiInteractOnVillageInfr => INpcUiInteractOnVillageInfrVerify.Verify(verifier, tablePos), 
			INpcUiInteractType_Union.INpcUiInteractOnSoundBox35 => INpcUiInteractOnSoundBox35Verify.Verify(verifier, tablePos), 
			INpcUiInteractType_Union.INpcUiInteractOnDollGrabDelivery => INpcUiInteractOnDollGrabDeliveryVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
