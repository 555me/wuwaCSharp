using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkItemPhoneMessageEmoji : ITalkItemPhoneMessageBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemPhoneMessageEmoji Instance;

	public override EPhoneMessageType Type => (EPhoneMessageType)Instance.Type;

	public virtual int EmojiId => Instance.EmojiId;

	public static ITalkItemPhoneMessageEmoji Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkItemPhoneMessageEmoji? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkItemPhoneMessageEmoji
		{
			Instance = instance.Value
		};
	}
}
