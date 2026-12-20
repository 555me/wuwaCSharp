namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public enum ITakePhoto2SuccessCameraBehaviorBase_Union : byte
{
	NONE,
	ITakePhoto2SuccessCameraBehaviorBase,
	ITakePhoto2KeepCameraOpen,
	ITakePhoto2CloseCameraAfterFinishActions,
	ITakePhoto2CloseCameraAfterRestriction
}
