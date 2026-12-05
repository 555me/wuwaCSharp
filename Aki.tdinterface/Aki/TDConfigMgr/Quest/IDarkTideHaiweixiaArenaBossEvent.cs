using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDarkTideHaiweixiaArenaBossEvent : IDarkTideBossEvent
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDarkTideHaiweixiaArenaBossEvent? FbInstance;

	protected new IDarkTideHaiweixiaArenaBossEvent_SetValue? PocoInterface;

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

	private IDarkTideHaiweixiaArenaBossEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideHaiweixiaArenaBossEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideHaiweixiaArenaBossEvent_SetValue());
	}

	public static IDarkTideHaiweixiaArenaBossEvent Create(Aki.TDConfigMgr.Quest.Fb.IDarkTideHaiweixiaArenaBossEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideHaiweixiaArenaBossEvent
		{
			FbInstance = instance
		};
	}

	public static IDarkTideHaiweixiaArenaBossEvent CreateFromSetValue(IDarkTideHaiweixiaArenaBossEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideHaiweixiaArenaBossEvent
		{
			PocoInterface = value
		};
	}

	public new IDarkTideHaiweixiaArenaBossEvent_SetValue ToSetValue()
	{
		return new IDarkTideHaiweixiaArenaBossEvent_SetValue
		{
			Type = Type
		};
	}
}
