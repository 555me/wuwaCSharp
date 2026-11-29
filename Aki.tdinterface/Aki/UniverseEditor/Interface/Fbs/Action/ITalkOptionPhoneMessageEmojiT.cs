namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionPhoneMessageEmojiT
{
	public ETalkOptionParamType Type { get; set; }

	public int EmojiId { get; set; }

	public byte NullMask { get; set; }

	public ITalkOptionPhoneMessageEmojiT()
	{
		Type = ETalkOptionParamType.QteSucceed;
		EmojiId = 0;
		NullMask = 0;
	}
}
