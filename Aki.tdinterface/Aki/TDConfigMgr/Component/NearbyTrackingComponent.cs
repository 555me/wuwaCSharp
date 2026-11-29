using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class NearbyTrackingComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.NearbyTrackingComponent? FbInstance;

	protected new NearbyTrackingComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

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

	public virtual bool? IsEnableWhileUnlock
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnableWhileUnlock;
			}
			return PocoInterface?.IsEnableWhileUnlock;
		}
		set
		{
			GetOrCreatePoco().IsEnableWhileUnlock = value;
		}
	}

	public virtual bool? IsEnbaleWhileHoming
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnbaleWhileHoming;
			}
			return PocoInterface?.IsEnbaleWhileHoming;
		}
		set
		{
			GetOrCreatePoco().IsEnbaleWhileHoming = value;
		}
	}

	public virtual INearbyTracking TrackingType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrackingType;
			}
			return PocoInterface?.TrackingType;
		}
		set
		{
			GetOrCreatePoco().TrackingType = value;
		}
	}

	private NearbyTrackingComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("NearbyTrackingComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new NearbyTrackingComponent_SetValue());
	}

	public static NearbyTrackingComponent Create(Aki.TDConfigMgr.Component.Fb.NearbyTrackingComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new NearbyTrackingComponent
		{
			FbInstance = instance
		};
	}

	public static NearbyTrackingComponent CreateFromSetValue(NearbyTrackingComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new NearbyTrackingComponent
		{
			PocoInterface = value
		};
	}

	public new NearbyTrackingComponent_SetValue ToSetValue()
	{
		return new NearbyTrackingComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			IsEnable = IsEnable,
			IsEnableWhileUnlock = IsEnableWhileUnlock,
			IsEnbaleWhileHoming = IsEnbaleWhileHoming,
			TrackingType = TrackingType
		};
	}
}
