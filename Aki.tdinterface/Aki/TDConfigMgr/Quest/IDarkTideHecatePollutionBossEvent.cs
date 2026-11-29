using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDarkTideHecatePollutionBossEvent : IDarkTideBossEvent
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDarkTideHecatePollutionBossEvent? FbInstance;

	protected new IDarkTideHecatePollutionBossEvent_SetValue? PocoInterface;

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

	private IDarkTideHecatePollutionBossEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideHecatePollutionBossEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideHecatePollutionBossEvent_SetValue());
	}

	public static IDarkTideHecatePollutionBossEvent Create(Aki.TDConfigMgr.Quest.Fb.IDarkTideHecatePollutionBossEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideHecatePollutionBossEvent
		{
			FbInstance = instance
		};
	}

	public static IDarkTideHecatePollutionBossEvent CreateFromSetValue(IDarkTideHecatePollutionBossEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideHecatePollutionBossEvent
		{
			PocoInterface = value
		};
	}

	public new IDarkTideHecatePollutionBossEvent_SetValue ToSetValue()
	{
		return new IDarkTideHecatePollutionBossEvent_SetValue
		{
			Type = Type
		};
	}
}
