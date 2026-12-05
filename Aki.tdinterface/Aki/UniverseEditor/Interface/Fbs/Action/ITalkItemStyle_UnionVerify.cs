using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITalkItemStyle_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITalkItemStyle_Union)typeId switch
		{
			ITalkItemStyle_Union.ITalkItemStyle => ITalkItemStyleVerify.Verify(verifier, tablePos), 
			ITalkItemStyle_Union.ITalkItemStyleInnerVoice => ITalkItemStyleInnerVoiceVerify.Verify(verifier, tablePos), 
			ITalkItemStyle_Union.ITalkItemStylePhoneSendError => ITalkItemStylePhoneSendErrorVerify.Verify(verifier, tablePos), 
			ITalkItemStyle_Union.ITalkItemStyleSceneUiSubtitle => ITalkItemStyleSceneUiSubtitleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
