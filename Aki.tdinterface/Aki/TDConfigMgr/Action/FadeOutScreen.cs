using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(FadeOutScreenConverter))]
public class FadeOutScreen : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FadeOutScreen? FbInstance;

	protected FadeOutScreen_SetValue? PocoInterface;

	private IEaseData _EaseCache;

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

	private FadeOutScreen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FadeOutScreen 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FadeOutScreen_SetValue());
	}

	public static FadeOutScreen Create(Aki.TDConfigMgr.Action.Fb.FadeOutScreen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FadeOutScreen
		{
			FbInstance = instance
		};
	}

	public static FadeOutScreen CreateFromSetValue(FadeOutScreen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FadeOutScreen
		{
			PocoInterface = value
		};
	}

	public FadeOutScreen_SetValue ToSetValue()
	{
		return new FadeOutScreen_SetValue
		{
			Ease = Ease,
			OnlyLowMemoryDeviceExecute = OnlyLowMemoryDeviceExecute
		};
	}
}
