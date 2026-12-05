using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientEventFlyingFlowerEvent
{
	protected Aki.TDConfigMgr.Action.Fb.IClientEventFlyingFlowerEvent? FbInstance;

	protected IClientEventFlyingFlowerEvent_SetValue? PocoInterface;

	public virtual EClientEventFlyingFlowerEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EClientEventFlyingFlowerEventType.UpdateSubtitle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IClientEventFlyingFlowerEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientEventFlyingFlowerEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientEventFlyingFlowerEvent_SetValue());
	}

	public static IClientEventFlyingFlowerEvent Create(Aki.TDConfigMgr.Action.Fb.IClientEventFlyingFlowerEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientEventFlyingFlowerEvent
		{
			FbInstance = instance
		};
	}

	public static IClientEventFlyingFlowerEvent CreateFromSetValue(IClientEventFlyingFlowerEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientEventFlyingFlowerEvent
		{
			PocoInterface = value
		};
	}

	public IClientEventFlyingFlowerEvent_SetValue ToSetValue()
	{
		return new IClientEventFlyingFlowerEvent_SetValue
		{
			Type = Type
		};
	}
}
