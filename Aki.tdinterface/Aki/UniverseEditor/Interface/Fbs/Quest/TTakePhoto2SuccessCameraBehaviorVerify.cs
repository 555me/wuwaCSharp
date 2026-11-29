using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TTakePhoto2SuccessCameraBehaviorVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTakePhoto2SuccessCameraBehavior)typeId switch
		{
			TTakePhoto2SuccessCameraBehavior.ITakePhoto2CloseCameraAfterFinishActions => ITakePhoto2CloseCameraAfterFinishActionsVerify.Verify(verifier, tablePos), 
			TTakePhoto2SuccessCameraBehavior.ITakePhoto2KeepCameraOpen => ITakePhoto2KeepCameraOpenVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
