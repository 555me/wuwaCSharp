using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSceneUiSubtitleTextVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSceneUiSubtitleText)typeId switch
		{
			TSceneUiSubtitleText.ISceneUiSubtitleTextFlow => ISceneUiSubtitleTextFlowVerify.Verify(verifier, tablePos), 
			TSceneUiSubtitleText.ISceneUiSubtitleTextKey => ISceneUiSubtitleTextKeyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
