using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TSceneTextVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSceneText)typeId switch
		{
			TSceneText.ISceneTextGuideUi => ISceneTextGuideUiVerify.Verify(verifier, tablePos), 
			TSceneText.ISceneTextSubtitleWithVoice => ISceneTextSubtitleWithVoiceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
