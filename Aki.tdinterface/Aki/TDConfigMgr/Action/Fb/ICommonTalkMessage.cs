using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICommonTalkMessage
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICommonTalkMessage Instance;

	public virtual string Text => Instance.Text;

	public virtual int? TalkerId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TalkerId;
		}
	}

	public virtual float? TextShowDelay
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.TextShowDelay;
		}
	}

	public virtual float? TextShowDuration
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.TextShowDuration;
		}
	}

	public static ICommonTalkMessage Create(Aki.UniverseEditor.Interface.Fbs.Action.ICommonTalkMessage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICommonTalkMessage
		{
			Instance = instance.Value
		};
	}
}
