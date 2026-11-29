using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FadeOutScreen : ActionParams
{
	private IFadeOutScreen Instance;

	private IEaseData? _EaseCache;

	private bool _EaseInited;

	public virtual IEaseData? Ease
	{
		get
		{
			if (_EaseInited)
			{
				return _EaseCache;
			}
			_EaseInited = true;
			_EaseCache = IEaseData.Create(Instance.Ease);
			return _EaseCache;
		}
	}

	public virtual bool? OnlyLowMemoryDeviceExecute
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.OnlyLowMemoryDeviceExecute;
		}
	}

	public static FadeOutScreen Create(IFadeOutScreen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FadeOutScreen
		{
			Instance = instance.Value
		};
	}
}
