using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISceneUiSubtitleTextBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISceneUiSubtitleTextBase_Union)typeId switch
		{
			ISceneUiSubtitleTextBase_Union.ISceneUiSubtitleTextBase => ISceneUiSubtitleTextBaseVerify.Verify(verifier, tablePos), 
			ISceneUiSubtitleTextBase_Union.ISceneUiSubtitleTextFlow => ISceneUiSubtitleTextFlowVerify.Verify(verifier, tablePos), 
			ISceneUiSubtitleTextBase_Union.ISceneUiSubtitleTextKey => ISceneUiSubtitleTextKeyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
