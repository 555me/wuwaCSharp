using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEasterEggTrackingEvent : ITrackingEventTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IEasterEggTrackingEvent? FbInstance;

	protected new IEasterEggTrackingEvent_SetValue? PocoInterface;

	public override ETrackingEventType Type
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

	public virtual int EasterEggId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EasterEggId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EasterEggId;
		}
		set
		{
			GetOrCreatePoco().EasterEggId = value;
		}
	}

	private IEasterEggTrackingEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEasterEggTrackingEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEasterEggTrackingEvent_SetValue());
	}

	public static IEasterEggTrackingEvent Create(Aki.TDConfigMgr.Action.Fb.IEasterEggTrackingEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEasterEggTrackingEvent
		{
			FbInstance = instance
		};
	}

	public static IEasterEggTrackingEvent CreateFromSetValue(IEasterEggTrackingEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEasterEggTrackingEvent
		{
			PocoInterface = value
		};
	}

	public new IEasterEggTrackingEvent_SetValue ToSetValue()
	{
		return new IEasterEggTrackingEvent_SetValue
		{
			Type = Type,
			EasterEggId = EasterEggId
		};
	}
}
