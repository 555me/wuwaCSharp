using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDarkTideWyvernPositionBossEvent : IDarkTideBossEvent
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDarkTideWyvernPositionBossEvent? FbInstance;

	protected new IDarkTideWyvernPositionBossEvent_SetValue? PocoInterface;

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

	private IDarkTideWyvernPositionBossEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideWyvernPositionBossEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideWyvernPositionBossEvent_SetValue());
	}

	public static IDarkTideWyvernPositionBossEvent Create(Aki.TDConfigMgr.Quest.Fb.IDarkTideWyvernPositionBossEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideWyvernPositionBossEvent
		{
			FbInstance = instance
		};
	}

	public static IDarkTideWyvernPositionBossEvent CreateFromSetValue(IDarkTideWyvernPositionBossEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideWyvernPositionBossEvent
		{
			PocoInterface = value
		};
	}

	public new IDarkTideWyvernPositionBossEvent_SetValue ToSetValue()
	{
		return new IDarkTideWyvernPositionBossEvent_SetValue
		{
			Type = Type
		};
	}
}
