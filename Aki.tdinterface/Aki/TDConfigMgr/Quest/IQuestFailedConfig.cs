using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestFailedConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestFailedConfig? FbInstance;

	protected IQuestFailedConfig_SetValue? PocoInterface;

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

	private IQuestFailedConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestFailedConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestFailedConfig_SetValue());
	}

	public static IQuestFailedConfig Create(Aki.TDConfigMgr.Quest.Fb.IQuestFailedConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestFailedConfig
		{
			FbInstance = instance
		};
	}

	public static IQuestFailedConfig CreateFromSetValue(IQuestFailedConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestFailedConfig
		{
			PocoInterface = value
		};
	}

	public IQuestFailedConfig_SetValue ToSetValue()
	{
		return new IQuestFailedConfig_SetValue
		{
			OnlineParticipateRule = OnlineParticipateRule
		};
	}
}
