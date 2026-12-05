using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITimeLimitOptionGroup
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITimeLimitOptionGroup Instance;

	private ITimeLimitOptionGroupDefault? _StyleCache;

	private bool _StyleInited;

	public virtual ITimeLimitOptionGroupDefault Style
	{
		get
		{
			if (_StyleInited)
			{
				return _StyleCache;
			}
			_StyleInited = true;
			_StyleCache = ITimeLimitOptionGroupDefault.Create(Instance.Style);
			return _StyleCache;
		}
	}

	public static ITimeLimitOptionGroup Create(Aki.UniverseEditor.Interface.Fbs.Action.ITimeLimitOptionGroup? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeLimitOptionGroup
		{
			Instance = instance.Value
		};
	}
}
