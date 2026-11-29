using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class PortalComponent : IComponentBase
{
	private IPortalComponent Instance;

	private Aki.TDConfigMgr.Component.IPortalMode _ConfigCache;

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

	public virtual Aki.TDConfigMgr.Component.IPortalMode Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ComponentReadHelper.ReadPortalComponent_Config(Instance);
			return _ConfigCache;
		}
	}

	public static PortalComponent Create(IPortalComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PortalComponent
		{
			Instance = instance.Value
		};
	}
}
