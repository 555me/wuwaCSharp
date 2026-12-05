using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class NoRenderPortalComponent : IComponentBase
{
	private INoRenderPortalComponent Instance;

	private IStaticNoRenderPortal? _ConfigCache;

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

	public virtual IStaticNoRenderPortal Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = IStaticNoRenderPortal.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static NoRenderPortalComponent Create(INoRenderPortalComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new NoRenderPortalComponent
		{
			Instance = instance.Value
		};
	}
}
