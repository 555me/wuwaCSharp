using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TAdjustPlayerCameraOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAdjustPlayerCameraOption)typeId switch
		{
			TAdjustPlayerCameraOption.IAdjustAxisLockCamera => IAdjustAxisLockCameraVerify.Verify(verifier, tablePos), 
			TAdjustPlayerCameraOption.IAdjustBasicCamera => IAdjustBasicCameraVerify.Verify(verifier, tablePos), 
			TAdjustPlayerCameraOption.IAdjustDialogCamera => IAdjustDialogCameraVerify.Verify(verifier, tablePos), 
			TAdjustPlayerCameraOption.IAdjustFirstPersonCamera => IAdjustFirstPersonCameraVerify.Verify(verifier, tablePos), 
			TAdjustPlayerCameraOption.IAdjustFixedCamera => IAdjustFixedCameraVerify.Verify(verifier, tablePos), 
			TAdjustPlayerCameraOption.IAdjustFixedLookAtCamera => IAdjustFixedLookAtCameraVerify.Verify(verifier, tablePos), 
			TAdjustPlayerCameraOption.IAdjustFixedSurveillanceCamera => IAdjustFixedSurveillanceCameraVerify.Verify(verifier, tablePos), 
			TAdjustPlayerCameraOption.IAdjustHorizontalCamera => IAdjustHorizontalCameraVerify.Verify(verifier, tablePos), 
			TAdjustPlayerCameraOption.IAdjustZoneFollowCamera => IAdjustZoneFollowCameraVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
