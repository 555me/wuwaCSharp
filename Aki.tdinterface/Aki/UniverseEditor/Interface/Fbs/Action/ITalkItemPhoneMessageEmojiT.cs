namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItemPhoneMessageEmojiT
{
	public EPhoneMessageType Type { get; set; }

	public int EmojiId { get; set; }

	public ITalkItemPhoneMessageEmojiT()
	{
		Type = EPhoneMessageType.Voice;
		EmojiId = 0;
	}
}
