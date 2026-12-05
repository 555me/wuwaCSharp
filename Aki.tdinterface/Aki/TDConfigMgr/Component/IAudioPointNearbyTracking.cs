using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAudioPointNearbyTracking : INearbyTracking
{
	protected new Aki.TDConfigMgr.Component.Fb.IAudioPointNearbyTracking? FbInstance;

	protected new IAudioPointNearbyTracking_SetValue? PocoInterface;

	public override ENearbyTrackingType Type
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

	public virtual int NearRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NearRadius;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.NearRadius;
		}
		set
		{
			GetOrCreatePoco().NearRadius = value;
		}
	}

	public virtual int MiddleRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MiddleRadius;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MiddleRadius;
		}
		set
		{
			GetOrCreatePoco().MiddleRadius = value;
		}
	}

	public virtual int FarRadius
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FarRadius;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FarRadius;
		}
		set
		{
			GetOrCreatePoco().FarRadius = value;
		}
	}

	private IAudioPointNearbyTracking_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAudioPointNearbyTracking 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAudioPointNearbyTracking_SetValue());
	}

	public static IAudioPointNearbyTracking Create(Aki.TDConfigMgr.Component.Fb.IAudioPointNearbyTracking? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAudioPointNearbyTracking
		{
			FbInstance = instance
		};
	}

	public static IAudioPointNearbyTracking CreateFromSetValue(IAudioPointNearbyTracking_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAudioPointNearbyTracking
		{
			PocoInterface = value
		};
	}

	public new IAudioPointNearbyTracking_SetValue ToSetValue()
	{
		return new IAudioPointNearbyTracking_SetValue
		{
			Type = Type,
			NearRadius = NearRadius,
			MiddleRadius = MiddleRadius,
			FarRadius = FarRadius
		};
	}
}
