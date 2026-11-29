using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTalkMessage
{
	protected Aki.TDConfigMgr.Action.Fb.ICommonTalkMessage? FbInstance;

	protected ICommonTalkMessage_SetValue? PocoInterface;

	public virtual string Text
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Text;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Text;
		}
		set
		{
			GetOrCreatePoco().Text = value;
		}
	}

	public virtual int? TalkerId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TalkerId;
			}
			return PocoInterface?.TalkerId;
		}
		set
		{
			GetOrCreatePoco().TalkerId = value;
		}
	}

	public virtual float? TextShowDelay
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextShowDelay;
			}
			return PocoInterface?.TextShowDelay;
		}
		set
		{
			GetOrCreatePoco().TextShowDelay = value;
		}
	}

	public virtual float? TextShowDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TextShowDuration;
			}
			return PocoInterface?.TextShowDuration;
		}
		set
		{
			GetOrCreatePoco().TextShowDuration = value;
		}
	}

	private ICommonTalkMessage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTalkMessage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTalkMessage_SetValue());
	}

	public static ICommonTalkMessage Create(Aki.TDConfigMgr.Action.Fb.ICommonTalkMessage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTalkMessage
		{
			FbInstance = instance
		};
	}

	public static ICommonTalkMessage CreateFromSetValue(ICommonTalkMessage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTalkMessage
		{
			PocoInterface = value
		};
	}

	public ICommonTalkMessage_SetValue ToSetValue()
	{
		return new ICommonTalkMessage_SetValue
		{
			Text = Text,
			TalkerId = TalkerId,
			TextShowDelay = TextShowDelay,
			TextShowDuration = TextShowDuration
		};
	}
}
