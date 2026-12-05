using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDarkTideChonglouTrialBossEvent : IDarkTideBossEvent
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDarkTideChonglouTrialBossEvent? FbInstance;

	protected new IDarkTideChonglouTrialBossEvent_SetValue? PocoInterface;

	public override EDarkTideBossEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDarkTideBossEventType.XinjilemuChase;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDarkTideChonglouTrialBossEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideChonglouTrialBossEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideChonglouTrialBossEvent_SetValue());
	}

	public static IDarkTideChonglouTrialBossEvent Create(Aki.TDConfigMgr.Quest.Fb.IDarkTideChonglouTrialBossEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideChonglouTrialBossEvent
		{
			FbInstance = instance
		};
	}

	public static IDarkTideChonglouTrialBossEvent CreateFromSetValue(IDarkTideChonglouTrialBossEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideChonglouTrialBossEvent
		{
			PocoInterface = value
		};
	}

	public new IDarkTideChonglouTrialBossEvent_SetValue ToSetValue()
	{
		return new IDarkTideChonglouTrialBossEvent_SetValue
		{
			Type = Type
		};
	}
}
