using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class CommonTip2 : ActionParams
{
	private ICommonTip2 Instance;

	private ICommonTip2PrepareCountdown? _TipOptionCache;

	private bool _TipOptionInited;

	public virtual ICommonTip2PrepareCountdown TipOption
	{
		get
		{
			if (_TipOptionInited)
			{
				return _TipOptionCache;
			}
			_TipOptionInited = true;
			_TipOptionCache = ICommonTip2PrepareCountdown.Create(Instance.TipOption);
			return _TipOptionCache;
		}
	}

	public static CommonTip2 Create(ICommonTip2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CommonTip2
		{
			Instance = instance.Value
		};
	}
}
