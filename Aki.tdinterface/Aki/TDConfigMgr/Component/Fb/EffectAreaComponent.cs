using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class EffectAreaComponent : IComponentBase
{
	private IEffectAreaComponent Instance;

	private IBuffArea? _ConfigCache;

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

	public virtual IBuffArea Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			_ConfigCache = IBuffArea.Create(Instance.Config);
			return _ConfigCache;
		}
	}

	public static EffectAreaComponent Create(IEffectAreaComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EffectAreaComponent
		{
			Instance = instance.Value
		};
	}
}
