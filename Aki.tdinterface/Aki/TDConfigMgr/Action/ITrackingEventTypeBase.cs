using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITrackingEventTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.ITrackingEventTypeBase? FbInstance;

	protected ITrackingEventTypeBase_SetValue? PocoInterface;

	public virtual ETrackingEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETrackingEventType.EasterEgg;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITrackingEventTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackingEventTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackingEventTypeBase_SetValue());
	}

	public static ITrackingEventTypeBase Create(Aki.TDConfigMgr.Action.Fb.ITrackingEventTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackingEventTypeBase
		{
			FbInstance = instance
		};
	}

	public static ITrackingEventTypeBase CreateFromSetValue(ITrackingEventTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackingEventTypeBase
		{
			PocoInterface = value
		};
	}

	public ITrackingEventTypeBase_SetValue ToSetValue()
	{
		return new ITrackingEventTypeBase_SetValue
		{
			Type = Type
		};
	}
}
