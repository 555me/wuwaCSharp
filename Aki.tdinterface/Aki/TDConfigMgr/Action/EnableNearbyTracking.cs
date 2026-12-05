using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnableNearbyTracking : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnableNearbyTracking? FbInstance;

	protected EnableNearbyTracking_SetValue? PocoInterface;

	public virtual bool IsEnable
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnable;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsEnable;
		}
		set
		{
			GetOrCreatePoco().IsEnable = value;
		}
	}

	public virtual IControlTrackingType? ControlType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ControlType;
			}
			return PocoInterface?.ControlType;
		}
		set
		{
			GetOrCreatePoco().ControlType = value;
		}
	}

	private EnableNearbyTracking_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnableNearbyTracking 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnableNearbyTracking_SetValue());
	}

	public static EnableNearbyTracking Create(Aki.TDConfigMgr.Action.Fb.EnableNearbyTracking? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnableNearbyTracking
		{
			FbInstance = instance
		};
	}

	public static EnableNearbyTracking CreateFromSetValue(EnableNearbyTracking_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnableNearbyTracking
		{
			PocoInterface = value
		};
	}

	public EnableNearbyTracking_SetValue ToSetValue()
	{
		return new EnableNearbyTracking_SetValue
		{
			IsEnable = IsEnable,
			ControlType = ControlType
		};
	}
}
