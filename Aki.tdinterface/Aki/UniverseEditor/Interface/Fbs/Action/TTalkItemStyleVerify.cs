using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTalkItemStyleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTalkItemStyle)typeId switch
		{
			TTalkItemStyle.ITalkItemStyleInnerVoice => ITalkItemStyleInnerVoiceVerify.Verify(verifier, tablePos), 
			TTalkItemStyle.ITalkItemStylePhoneSendError => ITalkItemStylePhoneSendErrorVerify.Verify(verifier, tablePos), 
			TTalkItemStyle.ITalkItemStyleSceneUiSubtitle => ITalkItemStyleSceneUiSubtitleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
