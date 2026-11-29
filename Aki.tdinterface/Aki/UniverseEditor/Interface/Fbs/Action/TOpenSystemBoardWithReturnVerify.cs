using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TOpenSystemBoardWithReturnVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TOpenSystemBoardWithReturn)typeId switch
		{
			TOpenSystemBoardWithReturn.IOpenConfirmBox2WithReturn => IOpenConfirmBox2WithReturnVerify.Verify(verifier, tablePos), 
			TOpenSystemBoardWithReturn.IOpenConfirmBoxWithReturn => IOpenConfirmBoxWithReturnVerify.Verify(verifier, tablePos), 
			TOpenSystemBoardWithReturn.IOpenFishingItemDeliveryWithReturn => IOpenFishingItemDeliveryWithReturnVerify.Verify(verifier, tablePos), 
			TOpenSystemBoardWithReturn.IOpenGiantDeliveryWithReturn => IOpenGiantDeliveryWithReturnVerify.Verify(verifier, tablePos), 
			TOpenSystemBoardWithReturn.IOpenGreatSwordChallengeResult => IOpenGreatSwordChallengeResultVerify.Verify(verifier, tablePos), 
			TOpenSystemBoardWithReturn.IOpenInfrastructureItemDeliveryWithReturn => IOpenInfrastructureItemDeliveryWithReturnVerify.Verify(verifier, tablePos), 
			TOpenSystemBoardWithReturn.IOpenMechaStuntTrackChallengeResultWithReturn => IOpenMechaStuntTrackChallengeResultWithReturnVerify.Verify(verifier, tablePos), 
			TOpenSystemBoardWithReturn.IOpenMotorRaceChallengeResultWithReturn => IOpenMotorRaceChallengeResultWithReturnVerify.Verify(verifier, tablePos), 
			TOpenSystemBoardWithReturn.IOpenSoaringChallengeResultWithReturn => IOpenSoaringChallengeResultWithReturnVerify.Verify(verifier, tablePos), 
			TOpenSystemBoardWithReturn.IOpenVillageInfrDeliveryWithReturn => IOpenVillageInfrDeliveryWithReturnVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
