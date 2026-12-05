using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ReboundComponent : IComponentBase
{
	private IReboundComponent Instance;

	private IForwardFrontRebound? _OptionCache;

	private bool _OptionInited;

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

	public virtual long BulletId => Instance.BulletId;

	public virtual IForwardFrontRebound Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			_OptionCache = IForwardFrontRebound.Create(Instance.Option);
			return _OptionCache;
		}
	}

	public static ReboundComponent Create(IReboundComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ReboundComponent
		{
			Instance = instance.Value
		};
	}
}
