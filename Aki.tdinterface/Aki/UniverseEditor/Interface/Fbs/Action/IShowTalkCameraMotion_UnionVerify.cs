using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IShowTalkCameraMotion_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IShowTalkCameraMotion_Union)typeId switch
		{
			IShowTalkCameraMotion_Union.IShowTalkCameraMotion => IShowTalkCameraMotionVerify.Verify(verifier, tablePos), 
			IShowTalkCameraMotion_Union.IShowTalkCameraMotionPreset => IShowTalkCameraMotionPresetVerify.Verify(verifier, tablePos), 
			IShowTalkCameraMotion_Union.IShowTalkCameraMotionTween => IShowTalkCameraMotionTweenVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
