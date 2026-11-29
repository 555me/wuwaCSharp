using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TurntableControlComponent : IComponentBase
{
	private ITurntableControlComponent Instance;

	private Aki.TDConfigMgr.Component.ITurntableControlType _ConfigCache;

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

	public virtual Aki.TDConfigMgr.Component.ITurntableControlType Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = ComponentReadHelper.ReadTurntableControlComponent_Config(Instance);
			return _ConfigCache;
		}
	}

	public static TurntableControlComponent Create(ITurntableControlComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TurntableControlComponent
		{
			Instance = instance.Value
		};
	}
}
