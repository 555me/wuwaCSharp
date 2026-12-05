using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDefaultAkEvent : IAkEventTypeConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IDefaultAkEvent? FbInstance;

	protected new IDefaultAkEvent_SetValue? PocoInterface;

	public override EAkEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAkEventType.Point;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDefaultAkEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDefaultAkEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDefaultAkEvent_SetValue());
	}

	public static IDefaultAkEvent Create(Aki.TDConfigMgr.Component.Fb.IDefaultAkEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDefaultAkEvent
		{
			FbInstance = instance
		};
	}

	public static IDefaultAkEvent CreateFromSetValue(IDefaultAkEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDefaultAkEvent
		{
			PocoInterface = value
		};
	}

	public new IDefaultAkEvent_SetValue ToSetValue()
	{
		return new IDefaultAkEvent_SetValue
		{
			Type = Type
		};
	}
}
