using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class JumpTalk : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.JumpTalk? FbInstance;

	protected JumpTalk_SetValue? PocoInterface;

	public virtual int TalkId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TalkId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TalkId;
		}
		set
		{
			GetOrCreatePoco().TalkId = value;
		}
	}

	private JumpTalk_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("JumpTalk 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new JumpTalk_SetValue());
	}

	public static JumpTalk Create(Aki.TDConfigMgr.Action.Fb.JumpTalk? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new JumpTalk
		{
			FbInstance = instance
		};
	}

	public static JumpTalk CreateFromSetValue(JumpTalk_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new JumpTalk
		{
			PocoInterface = value
		};
	}

	public JumpTalk_SetValue ToSetValue()
	{
		return new JumpTalk_SetValue
		{
			TalkId = TalkId
		};
	}
}
