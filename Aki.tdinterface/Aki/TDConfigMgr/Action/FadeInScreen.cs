using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(FadeInScreenConverter))]
public class FadeInScreen : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FadeInScreen? FbInstance;

	protected FadeInScreen_SetValue? PocoInterface;

	private IEaseData _EaseCache;

	private bool _EaseInited;

	public virtual EFadeUiOverride? TypeOverride
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TypeOverride;
			}
			return PocoInterface?.TypeOverride;
		}
		set
		{
			GetOrCreatePoco().TypeOverride = value;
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
			if (FbInstance != null)
			{
				_EaseCache = IEaseData.Create(FbInstance.Ease);
			}
			else
			{
				_EaseCache = PocoInterface?.Ease;
			}
			return _EaseCache;
		}
		set
		{
			GetOrCreatePoco().Ease = value;
			_EaseInited = false;
		}
	}

	public virtual EFadeInScreenShowType? ScreenType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScreenType;
			}
			return PocoInterface?.ScreenType;
		}
		set
		{
			GetOrCreatePoco().ScreenType = value;
		}
	}

	public virtual bool? KeepFadeAfterTreeEnd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepFadeAfterTreeEnd;
			}
			return PocoInterface?.KeepFadeAfterTreeEnd;
		}
		set
		{
			GetOrCreatePoco().KeepFadeAfterTreeEnd = value;
		}
	}

	public virtual bool? KeepFadeAfterTreeRollBack
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepFadeAfterTreeRollBack;
			}
			return PocoInterface?.KeepFadeAfterTreeRollBack;
		}
		set
		{
			GetOrCreatePoco().KeepFadeAfterTreeRollBack = value;
		}
	}

	public virtual IFadeBackgroundType? FadeBackground
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeBackground;
			}
			return PocoInterface?.FadeBackground;
		}
		set
		{
			GetOrCreatePoco().FadeBackground = value;
		}
	}

	public virtual bool? OnlyLowMemoryDeviceExecute
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.OnlyLowMemoryDeviceExecute;
			}
			return PocoInterface?.OnlyLowMemoryDeviceExecute;
		}
		set
		{
			GetOrCreatePoco().OnlyLowMemoryDeviceExecute = value;
		}
	}

	private FadeInScreen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FadeInScreen 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FadeInScreen_SetValue());
	}

	public static FadeInScreen Create(Aki.TDConfigMgr.Action.Fb.FadeInScreen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FadeInScreen
		{
			FbInstance = instance
		};
	}

	public static FadeInScreen CreateFromSetValue(FadeInScreen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FadeInScreen
		{
			PocoInterface = value
		};
	}

	public FadeInScreen_SetValue ToSetValue()
	{
		return new FadeInScreen_SetValue
		{
			TypeOverride = TypeOverride,
			Ease = Ease,
			ScreenType = ScreenType,
			KeepFadeAfterTreeEnd = KeepFadeAfterTreeEnd,
			KeepFadeAfterTreeRollBack = KeepFadeAfterTreeRollBack,
			FadeBackground = FadeBackground,
			OnlyLowMemoryDeviceExecute = OnlyLowMemoryDeviceExecute
		};
	}
}
