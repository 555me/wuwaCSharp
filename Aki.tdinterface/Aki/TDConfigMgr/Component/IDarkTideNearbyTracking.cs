using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDarkTideNearbyTracking : INearbyTracking
{
	protected new Aki.TDConfigMgr.Component.Fb.IDarkTideNearbyTracking? FbInstance;

	protected new IDarkTideNearbyTracking_SetValue? PocoInterface;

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

	public virtual int ShowRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShowRange;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ShowRange;
		}
		set
		{
			GetOrCreatePoco().ShowRange = value;
		}
	}

	public virtual int HideRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HideRange;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.HideRange;
		}
		set
		{
			GetOrCreatePoco().HideRange = value;
		}
	}

	private IDarkTideNearbyTracking_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideNearbyTracking 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideNearbyTracking_SetValue());
	}

	public static IDarkTideNearbyTracking Create(Aki.TDConfigMgr.Component.Fb.IDarkTideNearbyTracking? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideNearbyTracking
		{
			FbInstance = instance
		};
	}

	public static IDarkTideNearbyTracking CreateFromSetValue(IDarkTideNearbyTracking_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideNearbyTracking
		{
			PocoInterface = value
		};
	}

	public new IDarkTideNearbyTracking_SetValue ToSetValue()
	{
		return new IDarkTideNearbyTracking_SetValue
		{
			Type = Type,
			ShowRange = ShowRange,
			HideRange = HideRange
		};
	}
}
