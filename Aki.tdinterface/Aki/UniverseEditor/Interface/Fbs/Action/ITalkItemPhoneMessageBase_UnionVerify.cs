using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITalkItemPhoneMessageBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITalkItemPhoneMessageBase_Union)typeId switch
		{
			ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageBase => ITalkItemPhoneMessageBaseVerify.Verify(verifier, tablePos), 
			ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageVoice => ITalkItemPhoneMessageVoiceVerify.Verify(verifier, tablePos), 
			ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageEmoji => ITalkItemPhoneMessageEmojiVerify.Verify(verifier, tablePos), 
			ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageAttachment => ITalkItemPhoneMessageAttachmentVerify.Verify(verifier, tablePos), 
			ITalkItemPhoneMessageBase_Union.ITalkItemPhoneMessageSystemTip => ITalkItemPhoneMessageSystemTipVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
