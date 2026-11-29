using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IShowTalkFrameEventPosition
{
	protected Aki.TDConfigMgr.Action.Fb.IShowTalkFrameEventPosition? FbInstance;

	protected IShowTalkFrameEventPosition_SetValue? PocoInterface;

	public virtual int TalkItemId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TalkItemId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TalkItemId;
		}
		set
		{
			GetOrCreatePoco().TalkItemId = value;
		}
	}

	public virtual int Offset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Offset;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Offset;
		}
		set
		{
			GetOrCreatePoco().Offset = value;
		}
	}

	private IShowTalkFrameEventPosition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IShowTalkFrameEventPosition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IShowTalkFrameEventPosition_SetValue());
	}

	public static IShowTalkFrameEventPosition Create(Aki.TDConfigMgr.Action.Fb.IShowTalkFrameEventPosition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IShowTalkFrameEventPosition
		{
			FbInstance = instance
		};
	}

	public static IShowTalkFrameEventPosition CreateFromSetValue(IShowTalkFrameEventPosition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IShowTalkFrameEventPosition
		{
			PocoInterface = value
		};
	}

	public IShowTalkFrameEventPosition_SetValue ToSetValue()
	{
		return new IShowTalkFrameEventPosition_SetValue
		{
			TalkItemId = TalkItemId,
			Offset = Offset
		};
	}
}
