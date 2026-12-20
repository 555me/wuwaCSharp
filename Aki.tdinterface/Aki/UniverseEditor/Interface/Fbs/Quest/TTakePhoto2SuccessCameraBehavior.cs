namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public enum TTakePhoto2SuccessCameraBehavior : byte
{
	NONE,
	ITakePhoto2CloseCameraAfterFinishActions,
	ITakePhoto2CloseCameraAfterRestriction,
	ITakePhoto2KeepCameraOpen
}
