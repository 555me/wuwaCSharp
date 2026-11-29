using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITeleportTransitionWithCustomScreen : ITeleportTransitionType
{
	protected new Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithCustomScreen? FbInstance;

	protected new ITeleportTransitionWithCustomScreen_SetValue? PocoInterface;

	private IFadeBackgroundFadeInEffect _FadeInEffectCache;

	private bool _FadeInEffectInited;

	private IFadeBackgroundFadeOutEffect _FadeOutEffectCache;

	private bool _FadeOutEffectInited;

	private ICustomShowUi _CustomShowUiCache;

	private bool _CustomShowUiInited;

	public override ETeleportTransitionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ICustomScreenTypeBase ScreenType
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

	public virtual IFadeBackgroundFadeInEffect? FadeInEffect
	{
		get
		{
			if (_FadeInEffectInited)
			{
				return _FadeInEffectCache;
			}
			_FadeInEffectInited = true;
			if (FbInstance != null)
			{
				_FadeInEffectCache = IFadeBackgroundFadeInEffect.Create(FbInstance.FadeInEffect);
			}
			else
			{
				_FadeInEffectCache = PocoInterface?.FadeInEffect;
			}
			return _FadeInEffectCache;
		}
		set
		{
			GetOrCreatePoco().FadeInEffect = value;
			_FadeInEffectInited = false;
		}
	}

	public virtual IFadeBackgroundFadeOutEffect? FadeOutEffect
	{
		get
		{
			if (_FadeOutEffectInited)
			{
				return _FadeOutEffectCache;
			}
			_FadeOutEffectInited = true;
			if (FbInstance != null)
			{
				_FadeOutEffectCache = IFadeBackgroundFadeOutEffect.Create(FbInstance.FadeOutEffect);
			}
			else
			{
				_FadeOutEffectCache = PocoInterface?.FadeOutEffect;
			}
			return _FadeOutEffectCache;
		}
		set
		{
			GetOrCreatePoco().FadeOutEffect = value;
			_FadeOutEffectInited = false;
		}
	}

	public virtual float? KeepTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepTime;
			}
			return PocoInterface?.KeepTime;
		}
		set
		{
			GetOrCreatePoco().KeepTime = value;
		}
	}

	public virtual ICustomShowUi? CustomShowUi
	{
		get
		{
			if (_CustomShowUiInited)
			{
				return _CustomShowUiCache;
			}
			_CustomShowUiInited = true;
			if (FbInstance != null)
			{
				_CustomShowUiCache = ICustomShowUi.Create(FbInstance.CustomShowUi);
			}
			else
			{
				_CustomShowUiCache = PocoInterface?.CustomShowUi;
			}
			return _CustomShowUiCache;
		}
		set
		{
			GetOrCreatePoco().CustomShowUi = value;
			_CustomShowUiInited = false;
		}
	}

	public virtual string? StartAkEvent
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StartAkEvent;
			}
			return PocoInterface?.StartAkEvent;
		}
		set
		{
			GetOrCreatePoco().StartAkEvent = value;
		}
	}

	private ITeleportTransitionWithCustomScreen_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITeleportTransitionWithCustomScreen 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITeleportTransitionWithCustomScreen_SetValue());
	}

	public static ITeleportTransitionWithCustomScreen Create(Aki.TDConfigMgr.Action.Fb.ITeleportTransitionWithCustomScreen? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITeleportTransitionWithCustomScreen
		{
			FbInstance = instance
		};
	}

	public static ITeleportTransitionWithCustomScreen CreateFromSetValue(ITeleportTransitionWithCustomScreen_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITeleportTransitionWithCustomScreen
		{
			PocoInterface = value
		};
	}

	public new ITeleportTransitionWithCustomScreen_SetValue ToSetValue()
	{
		return new ITeleportTransitionWithCustomScreen_SetValue
		{
			Type = Type,
			ScreenType = ScreenType,
			FadeInEffect = FadeInEffect,
			FadeOutEffect = FadeOutEffect,
			KeepTime = KeepTime,
			CustomShowUi = CustomShowUi,
			StartAkEvent = StartAkEvent
		};
	}
}
