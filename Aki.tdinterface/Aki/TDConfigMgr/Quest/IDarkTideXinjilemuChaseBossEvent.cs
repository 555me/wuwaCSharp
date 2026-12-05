using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDarkTideXinjilemuChaseBossEvent : IDarkTideBossEvent
{
	protected new Aki.TDConfigMgr.Quest.Fb.IDarkTideXinjilemuChaseBossEvent? FbInstance;

	protected new IDarkTideXinjilemuChaseBossEvent_SetValue? PocoInterface;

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

	private IDarkTideXinjilemuChaseBossEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideXinjilemuChaseBossEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideXinjilemuChaseBossEvent_SetValue());
	}

	public static IDarkTideXinjilemuChaseBossEvent Create(Aki.TDConfigMgr.Quest.Fb.IDarkTideXinjilemuChaseBossEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideXinjilemuChaseBossEvent
		{
			FbInstance = instance
		};
	}

	public static IDarkTideXinjilemuChaseBossEvent CreateFromSetValue(IDarkTideXinjilemuChaseBossEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideXinjilemuChaseBossEvent
		{
			PocoInterface = value
		};
	}

	public new IDarkTideXinjilemuChaseBossEvent_SetValue ToSetValue()
	{
		return new IDarkTideXinjilemuChaseBossEvent_SetValue
		{
			Type = Type
		};
	}
}
