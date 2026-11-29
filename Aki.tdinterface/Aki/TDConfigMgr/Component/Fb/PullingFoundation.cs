using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class PullingFoundation : IComponentBase
{
	private IPullingFoundation Instance;

	private IPullingCategoryMatchingFoundation? _ConfigCache;

	private bool _ConfigInited;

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

	public virtual IPullingCategoryMatchingFoundation Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = IPullingCategoryMatchingFoundation.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static PullingFoundation Create(IPullingFoundation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PullingFoundation
		{
			Instance = instance.Value
		};
	}
}
