using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPetalGrabEvent
{
	protected Aki.TDConfigMgr.Component.Fb.IPetalGrabEvent? FbInstance;

	protected IPetalGrabEvent_SetValue? PocoInterface;

	public virtual EPetalGrabEventType EventType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EventType;
			}
			if (PocoInterface == null)
			{
				return EPetalGrabEventType.Grabbed;
			}
			return PocoInterface.EventType;
		}
		set
		{
			GetOrCreatePoco().EventType = value;
		}
	}

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private IPetalGrabEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPetalGrabEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPetalGrabEvent_SetValue());
	}

	public static IPetalGrabEvent Create(Aki.TDConfigMgr.Component.Fb.IPetalGrabEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPetalGrabEvent
		{
			FbInstance = instance
		};
	}

	public static IPetalGrabEvent CreateFromSetValue(IPetalGrabEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPetalGrabEvent
		{
			PocoInterface = value
		};
	}

	public IPetalGrabEvent_SetValue ToSetValue()
	{
		return new IPetalGrabEvent_SetValue
		{
			EventType = EventType,
			State = State
		};
	}
}
