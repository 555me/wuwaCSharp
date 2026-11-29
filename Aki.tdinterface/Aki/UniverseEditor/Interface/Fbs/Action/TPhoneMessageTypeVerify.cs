using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TPhoneMessageTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPhoneMessageType)typeId switch
		{
			TPhoneMessageType.ITalkItemPhoneMessageAttachment => ITalkItemPhoneMessageAttachmentVerify.Verify(verifier, tablePos), 
			TPhoneMessageType.ITalkItemPhoneMessageEmoji => ITalkItemPhoneMessageEmojiVerify.Verify(verifier, tablePos), 
			TPhoneMessageType.ITalkItemPhoneMessageSystemTip => ITalkItemPhoneMessageSystemTipVerify.Verify(verifier, tablePos), 
			TPhoneMessageType.ITalkItemPhoneMessageVoice => ITalkItemPhoneMessageVoiceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
