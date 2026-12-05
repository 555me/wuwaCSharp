using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class DynamicLevelPlayRandomPointComponent : IComponentBase
{
	private IDynamicLevelPlayRandomPointComponent Instance;

	private IDynamicLevelPlayDarkTide? _DynamicLevelPlayCache;

	private bool _DynamicLevelPlayInited;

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

	public virtual IDynamicLevelPlayDarkTide DynamicLevelPlay
	{
		get
		{
			if (_DynamicLevelPlayInited)
			{
				return _DynamicLevelPlayCache;
			}
			_DynamicLevelPlayInited = true;
			_DynamicLevelPlayCache = IDynamicLevelPlayDarkTide.Create(Instance.DynamicLevelPlay);
			return _DynamicLevelPlayCache;
		}
	}

	public static DynamicLevelPlayRandomPointComponent Create(IDynamicLevelPlayRandomPointComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DynamicLevelPlayRandomPointComponent
		{
			Instance = instance.Value
		};
	}
}
