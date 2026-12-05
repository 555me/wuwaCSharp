using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class NearbyTrackingComponent : IComponentBase
{
	private INearbyTrackingComponent Instance;

	private Aki.TDConfigMgr.Component.INearbyTracking _TrackingTypeCache;

	private bool _TrackingTypeInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual bool IsEnable => Instance.IsEnable;

	public virtual bool? IsEnableWhileUnlock
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsEnableWhileUnlock;
		}
	}

	public virtual bool? IsEnbaleWhileHoming
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.IsEnbaleWhileHoming;
		}
	}

	public virtual Aki.TDConfigMgr.Component.INearbyTracking TrackingType
	{
		get
		{
			if (_TrackingTypeInited)
			{
				return _TrackingTypeCache;
			}
			_TrackingTypeInited = true;
			_TrackingTypeCache = ComponentReadHelper.ReadNearbyTrackingComponent_TrackingType(Instance);
			return _TrackingTypeCache;
		}
	}

	public static NearbyTrackingComponent Create(INearbyTrackingComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new NearbyTrackingComponent
		{
			Instance = instance.Value
		};
	}
}
