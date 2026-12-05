using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class INearbyTracking
{
	protected Aki.TDConfigMgr.Component.Fb.INearbyTracking? FbInstance;

	protected INearbyTracking_SetValue? PocoInterface;

	public virtual ENearbyTrackingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENearbyTrackingType.Icon;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private INearbyTracking_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INearbyTracking 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INearbyTracking_SetValue());
	}

	public static INearbyTracking Create(Aki.TDConfigMgr.Component.Fb.INearbyTracking? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INearbyTracking
		{
			FbInstance = instance
		};
	}

	public static INearbyTracking CreateFromSetValue(INearbyTracking_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INearbyTracking
		{
			PocoInterface = value
		};
	}

	public INearbyTracking_SetValue ToSetValue()
	{
		return new INearbyTracking_SetValue
		{
			Type = Type
		};
	}
}
