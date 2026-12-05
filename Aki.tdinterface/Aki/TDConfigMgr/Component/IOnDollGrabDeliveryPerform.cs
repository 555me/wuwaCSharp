using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IOnDollGrabDeliveryPerform
{
	protected Aki.TDConfigMgr.Component.Fb.IOnDollGrabDeliveryPerform? FbInstance;

	protected IOnDollGrabDeliveryPerform_SetValue? PocoInterface;

	private PlayFlow _FlowCache;

	private bool _FlowInited;

	public virtual string? EventMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EventMontage;
			}
			return PocoInterface?.EventMontage;
		}
		set
		{
			GetOrCreatePoco().EventMontage = value;
		}
	}

	public virtual string? StandByMontage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StandByMontage;
			}
			return PocoInterface?.StandByMontage;
		}
		set
		{
			GetOrCreatePoco().StandByMontage = value;
		}
	}

	public virtual PlayFlow? Flow
	{
		get
		{
			if (_FlowInited)
			{
				return _FlowCache;
			}
			_FlowInited = true;
			if (FbInstance != null)
			{
				_FlowCache = PlayFlow.Create(FbInstance.Flow);
			}
			else
			{
				_FlowCache = PocoInterface?.Flow;
			}
			return _FlowCache;
		}
		set
		{
			GetOrCreatePoco().Flow = value;
			_FlowInited = false;
		}
	}

	public virtual float? PerformDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformDuration;
			}
			return PocoInterface?.PerformDuration;
		}
		set
		{
			GetOrCreatePoco().PerformDuration = value;
		}
	}

	private IOnDollGrabDeliveryPerform_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOnDollGrabDeliveryPerform 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOnDollGrabDeliveryPerform_SetValue());
	}

	public static IOnDollGrabDeliveryPerform Create(Aki.TDConfigMgr.Component.Fb.IOnDollGrabDeliveryPerform? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOnDollGrabDeliveryPerform
		{
			FbInstance = instance
		};
	}

	public static IOnDollGrabDeliveryPerform CreateFromSetValue(IOnDollGrabDeliveryPerform_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOnDollGrabDeliveryPerform
		{
			PocoInterface = value
		};
	}

	public IOnDollGrabDeliveryPerform_SetValue ToSetValue()
	{
		return new IOnDollGrabDeliveryPerform_SetValue
		{
			EventMontage = EventMontage,
			StandByMontage = StandByMontage,
			Flow = Flow,
			PerformDuration = PerformDuration
		};
	}
}
