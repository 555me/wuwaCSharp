using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IChildQuestConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IChildQuestConfig? FbInstance;

	protected IChildQuestConfig_SetValue? PocoInterface;

	public virtual EOnlineParticipateRule? OnlineParticipateRule
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OnlineParticipateRule;
			}
			return PocoInterface?.OnlineParticipateRule;
		}
		set
		{
			GetOrCreatePoco().OnlineParticipateRule = value;
		}
	}

	private IChildQuestConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChildQuestConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChildQuestConfig_SetValue());
	}

	public static IChildQuestConfig Create(Aki.TDConfigMgr.Quest.Fb.IChildQuestConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChildQuestConfig
		{
			FbInstance = instance
		};
	}

	public static IChildQuestConfig CreateFromSetValue(IChildQuestConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChildQuestConfig
		{
			PocoInterface = value
		};
	}

	public IChildQuestConfig_SetValue ToSetValue()
	{
		return new IChildQuestConfig_SetValue
		{
			OnlineParticipateRule = OnlineParticipateRule
		};
	}
}
