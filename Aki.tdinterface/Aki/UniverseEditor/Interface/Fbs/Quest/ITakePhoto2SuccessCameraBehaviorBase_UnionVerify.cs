using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ITakePhoto2SuccessCameraBehaviorBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITakePhoto2SuccessCameraBehaviorBase_Union)typeId switch
		{
			ITakePhoto2SuccessCameraBehaviorBase_Union.ITakePhoto2SuccessCameraBehaviorBase => ITakePhoto2SuccessCameraBehaviorBaseVerify.Verify(verifier, tablePos), 
			ITakePhoto2SuccessCameraBehaviorBase_Union.ITakePhoto2KeepCameraOpen => ITakePhoto2KeepCameraOpenVerify.Verify(verifier, tablePos), 
			ITakePhoto2SuccessCameraBehaviorBase_Union.ITakePhoto2CloseCameraAfterFinishActions => ITakePhoto2CloseCameraAfterFinishActionsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
