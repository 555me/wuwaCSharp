using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IDarkTideBossEvent
{
	protected Aki.TDConfigMgr.Quest.Fb.IDarkTideBossEvent? FbInstance;

	protected IDarkTideBossEvent_SetValue? PocoInterface;

	public virtual EDarkTideBossEventType Type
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

	private IDarkTideBossEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideBossEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideBossEvent_SetValue());
	}

	public static IDarkTideBossEvent Create(Aki.TDConfigMgr.Quest.Fb.IDarkTideBossEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideBossEvent
		{
			FbInstance = instance
		};
	}

	public static IDarkTideBossEvent CreateFromSetValue(IDarkTideBossEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideBossEvent
		{
			PocoInterface = value
		};
	}

	public IDarkTideBossEvent_SetValue ToSetValue()
	{
		return new IDarkTideBossEvent_SetValue
		{
			Type = Type
		};
	}
}
