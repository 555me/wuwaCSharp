using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class WindSourceComponent : IComponentBase
{
	private IWindSourceComponent Instance;

	private IWindDirectional? _WindSourceCache;

	private bool _WindSourceInited;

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

	public virtual IWindDirectional WindSource
	{
		get
		{
			if (_WindSourceInited)
			{
				return _WindSourceCache;
			}
			_WindSourceInited = true;
			_WindSourceCache = IWindDirectional.Create(Instance.WindSource);
			return _WindSourceCache;
		}
	}

	public static WindSourceComponent Create(IWindSourceComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new WindSourceComponent
		{
			Instance = instance.Value
		};
	}
}
