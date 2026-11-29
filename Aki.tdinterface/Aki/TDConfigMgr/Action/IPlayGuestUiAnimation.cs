using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayGuestUiAnimation : IGuestOperateUiAnimationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayGuestUiAnimation? FbInstance;

	protected new IPlayGuestUiAnimation_SetValue? PocoInterface;

	private IPlayGuestCartethyia _PlayGuestUiAnimationCache;

	private bool _PlayGuestUiAnimationInited;

	public override EGuestOperateUiAnimation Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGuestOperateUiAnimation.Play;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IPlayGuestCartethyia PlayGuestUiAnimation
	{
		get
		{
			if (_PlayGuestUiAnimationInited)
			{
				return _PlayGuestUiAnimationCache;
			}
			_PlayGuestUiAnimationInited = true;
			if (FbInstance != null)
			{
				_PlayGuestUiAnimationCache = IPlayGuestCartethyia.Create(FbInstance.PlayGuestUiAnimation);
			}
			else
			{
				_PlayGuestUiAnimationCache = PocoInterface?.PlayGuestUiAnimation;
			}
			return _PlayGuestUiAnimationCache;
		}
		set
		{
			GetOrCreatePoco().PlayGuestUiAnimation = value;
			_PlayGuestUiAnimationInited = false;
		}
	}

	private IPlayGuestUiAnimation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayGuestUiAnimation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayGuestUiAnimation_SetValue());
	}

	public static IPlayGuestUiAnimation Create(Aki.TDConfigMgr.Action.Fb.IPlayGuestUiAnimation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayGuestUiAnimation
		{
			FbInstance = instance
		};
	}

	public static IPlayGuestUiAnimation CreateFromSetValue(IPlayGuestUiAnimation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayGuestUiAnimation
		{
			PocoInterface = value
		};
	}

	public new IPlayGuestUiAnimation_SetValue ToSetValue()
	{
		return new IPlayGuestUiAnimation_SetValue
		{
			Type = Type,
			PlayGuestUiAnimation = PlayGuestUiAnimation
		};
	}
}
