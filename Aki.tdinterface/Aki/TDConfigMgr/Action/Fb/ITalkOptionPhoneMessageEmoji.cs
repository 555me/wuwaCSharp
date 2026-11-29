using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkOptionPhoneMessageEmoji : ITalkOptionParamType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionPhoneMessageEmoji Instance;

	public override ETalkOptionParamType Type => (ETalkOptionParamType)Instance.Type;

	public virtual int? EmojiId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.EmojiId;
		}
	}

	public static ITalkOptionPhoneMessageEmoji Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkOptionPhoneMessageEmoji? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkOptionPhoneMessageEmoji
		{
			Instance = instance.Value
		};
	}
}
