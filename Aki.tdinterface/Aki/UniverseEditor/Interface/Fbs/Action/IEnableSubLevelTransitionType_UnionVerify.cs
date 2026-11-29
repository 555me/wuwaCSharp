using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IEnableSubLevelTransitionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEnableSubLevelTransitionType_Union)typeId switch
		{
			IEnableSubLevelTransitionType_Union.IEnableSubLevelTransitionType => IEnableSubLevelTransitionTypeVerify.Verify(verifier, tablePos), 
			IEnableSubLevelTransitionType_Union.IEnableSubLevelTransitionWithSceneCapture => IEnableSubLevelTransitionWithSceneCaptureVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
