using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class FollowTrackComponent : IComponentBase
{
	private IFollowTrackComponent Instance;

	private Aki.TDConfigMgr.Component.IFollowTrackEndType _EndTypeCache;

	private bool _EndTypeInited;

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

	public virtual float Range => Instance.Range;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual Aki.TDConfigMgr.Component.IFollowTrackEndType EndType
	{
		get
		{
			if (_EndTypeInited)
			{
				return _EndTypeCache;
			}
			_EndTypeInited = true;
			_EndTypeCache = ComponentReadHelper.ReadFollowTrackComponent_EndType(Instance);
			return _EndTypeCache;
		}
	}

	public static FollowTrackComponent Create(IFollowTrackComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FollowTrackComponent
		{
			Instance = instance.Value
		};
	}
}
