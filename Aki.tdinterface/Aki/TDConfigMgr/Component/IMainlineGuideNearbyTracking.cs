using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMainlineGuideNearbyTracking : INearbyTracking
{
	protected new Aki.TDConfigMgr.Component.Fb.IMainlineGuideNearbyTracking? FbInstance;

	protected new IMainlineGuideNearbyTracking_SetValue? PocoInterface;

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

	public virtual string EffectDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectDaPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EffectDaPath;
		}
		set
		{
			GetOrCreatePoco().EffectDaPath = value;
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

	private IMainlineGuideNearbyTracking_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMainlineGuideNearbyTracking_SetValue());
	}

	public static IMainlineGuideNearbyTracking Create(Aki.TDConfigMgr.Component.Fb.IMainlineGuideNearbyTracking? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMainlineGuideNearbyTracking
		{
			FbInstance = instance
		};
	}

	public static IMainlineGuideNearbyTracking CreateFromSetValue(IMainlineGuideNearbyTracking_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMainlineGuideNearbyTracking
		{
			PocoInterface = value
		};
	}

	public new IMainlineGuideNearbyTracking_SetValue ToSetValue()
	{
		return new IMainlineGuideNearbyTracking_SetValue
		{
			Type = Type,
			EffectDaPath = EffectDaPath,
			ShowRange = ShowRange,
			HideRange = HideRange
		};
	}
}
