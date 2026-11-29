using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TShowTalkCameraMotionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TShowTalkCameraMotion)typeId switch
		{
			TShowTalkCameraMotion.IShowTalkCameraMotionPreset => IShowTalkCameraMotionPresetVerify.Verify(verifier, tablePos), 
			TShowTalkCameraMotion.IShowTalkCameraMotionTween => IShowTalkCameraMotionTweenVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
