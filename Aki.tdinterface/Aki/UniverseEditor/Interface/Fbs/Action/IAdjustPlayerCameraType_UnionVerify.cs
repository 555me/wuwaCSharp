using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IAdjustPlayerCameraType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAdjustPlayerCameraType_Union)typeId switch
		{
			IAdjustPlayerCameraType_Union.IAdjustPlayerCameraType => IAdjustPlayerCameraTypeVerify.Verify(verifier, tablePos), 
			IAdjustPlayerCameraType_Union.IAdjustBasicCamera => IAdjustBasicCameraVerify.Verify(verifier, tablePos), 
			IAdjustPlayerCameraType_Union.IAdjustHorizontalCamera => IAdjustHorizontalCameraVerify.Verify(verifier, tablePos), 
			IAdjustPlayerCameraType_Union.IAdjustDialogCamera => IAdjustDialogCameraVerify.Verify(verifier, tablePos), 
			IAdjustPlayerCameraType_Union.IAdjustFixedCamera => IAdjustFixedCameraVerify.Verify(verifier, tablePos), 
			IAdjustPlayerCameraType_Union.IAdjustAxisLockCamera => IAdjustAxisLockCameraVerify.Verify(verifier, tablePos), 
			IAdjustPlayerCameraType_Union.IAdjustFirstPersonCamera => IAdjustFirstPersonCameraVerify.Verify(verifier, tablePos), 
			IAdjustPlayerCameraType_Union.IAdjustFixedLookAtCamera => IAdjustFixedLookAtCameraVerify.Verify(verifier, tablePos), 
			IAdjustPlayerCameraType_Union.IAdjustZoneFollowCamera => IAdjustZoneFollowCameraVerify.Verify(verifier, tablePos), 
			IAdjustPlayerCameraType_Union.IAdjustFixedSurveillanceCamera => IAdjustFixedSurveillanceCameraVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
