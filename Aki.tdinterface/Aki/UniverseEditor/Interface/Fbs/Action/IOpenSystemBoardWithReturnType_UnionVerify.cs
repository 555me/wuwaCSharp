using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IOpenSystemBoardWithReturnType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IOpenSystemBoardWithReturnType_Union)typeId switch
		{
			IOpenSystemBoardWithReturnType_Union.IOpenSystemBoardWithReturnType => IOpenSystemBoardWithReturnTypeVerify.Verify(verifier, tablePos), 
			IOpenSystemBoardWithReturnType_Union.IOpenConfirmBoxWithReturn => IOpenConfirmBoxWithReturnVerify.Verify(verifier, tablePos), 
			IOpenSystemBoardWithReturnType_Union.IOpenConfirmBox2WithReturn => IOpenConfirmBox2WithReturnVerify.Verify(verifier, tablePos), 
			IOpenSystemBoardWithReturnType_Union.IOpenSoaringChallengeResultWithReturn => IOpenSoaringChallengeResultWithReturnVerify.Verify(verifier, tablePos), 
			IOpenSystemBoardWithReturnType_Union.IOpenMotorRaceChallengeResultWithReturn => IOpenMotorRaceChallengeResultWithReturnVerify.Verify(verifier, tablePos), 
			IOpenSystemBoardWithReturnType_Union.IOpenMechaStuntTrackChallengeResultWithReturn => IOpenMechaStuntTrackChallengeResultWithReturnVerify.Verify(verifier, tablePos), 
			IOpenSystemBoardWithReturnType_Union.IOpenFishingItemDeliveryWithReturn => IOpenFishingItemDeliveryWithReturnVerify.Verify(verifier, tablePos), 
			IOpenSystemBoardWithReturnType_Union.IOpenInfrastructureItemDeliveryWithReturn => IOpenInfrastructureItemDeliveryWithReturnVerify.Verify(verifier, tablePos), 
			IOpenSystemBoardWithReturnType_Union.IOpenVillageInfrDeliveryWithReturn => IOpenVillageInfrDeliveryWithReturnVerify.Verify(verifier, tablePos), 
			IOpenSystemBoardWithReturnType_Union.IOpenGreatSwordChallengeResult => IOpenGreatSwordChallengeResultVerify.Verify(verifier, tablePos), 
			IOpenSystemBoardWithReturnType_Union.IOpenGiantDeliveryWithReturn => IOpenGiantDeliveryWithReturnVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
