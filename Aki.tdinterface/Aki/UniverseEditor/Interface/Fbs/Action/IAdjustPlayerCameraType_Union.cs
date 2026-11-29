namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IAdjustPlayerCameraType_Union : byte
{
	NONE,
	IAdjustPlayerCameraType,
	IAdjustBasicCamera,
	IAdjustHorizontalCamera,
	IAdjustDialogCamera,
	IAdjustFixedCamera,
	IAdjustAxisLockCamera,
	IAdjustFirstPersonCamera,
	IAdjustFixedLookAtCamera,
	IAdjustZoneFollowCamera,
	IAdjustFixedSurveillanceCamera
}
