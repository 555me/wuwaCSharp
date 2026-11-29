using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FadeInScreen : ActionParams
{
	private IFadeInScreen Instance;

	private IEaseData? _EaseCache;

	private bool _EaseInited;

	private Aki.TDConfigMgr.Action.IFadeBackgroundType _FadeBackgroundCache;

	private bool _FadeBackgroundInited;

	public virtual EFadeUiOverride? TypeOverride
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EFadeUiOverride)Instance.TypeOverride;
		}
	}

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

	public virtual EFadeInScreenShowType? ScreenType
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return (EFadeInScreenShowType)Instance.ScreenType;
		}
	}

	public virtual bool? KeepFadeAfterTreeEnd
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.KeepFadeAfterTreeEnd;
		}
	}

	public virtual bool? KeepFadeAfterTreeRollBack
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.KeepFadeAfterTreeRollBack;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IFadeBackgroundType FadeBackground
	{
		get
		{
			if (_FadeBackgroundInited)
			{
				return _FadeBackgroundCache;
			}
			_FadeBackgroundInited = true;
			_FadeBackgroundCache = ActionReadHelper.ReadFadeInScreen_FadeBackground(Instance);
			return _FadeBackgroundCache;
		}
	}

	public virtual bool? OnlyLowMemoryDeviceExecute
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.OnlyLowMemoryDeviceExecute;
		}
	}

	public static FadeInScreen Create(IFadeInScreen? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FadeInScreen
		{
			Instance = instance.Value
		};
	}
}
