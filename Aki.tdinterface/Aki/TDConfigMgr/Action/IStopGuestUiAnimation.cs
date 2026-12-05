using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStopGuestUiAnimation : IGuestOperateUiAnimationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IStopGuestUiAnimation? FbInstance;

	protected new IStopGuestUiAnimation_SetValue? PocoInterface;

	private IStopGuestCartethyia _StopGuestUiAnimationCache;

	private bool _StopGuestUiAnimationInited;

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

	public virtual IStopGuestCartethyia StopGuestUiAnimation
	{
		get
		{
			if (_StopGuestUiAnimationInited)
			{
				return _StopGuestUiAnimationCache;
			}
			_StopGuestUiAnimationInited = true;
			if (FbInstance != null)
			{
				_StopGuestUiAnimationCache = IStopGuestCartethyia.Create(FbInstance.StopGuestUiAnimation);
			}
			else
			{
				_StopGuestUiAnimationCache = PocoInterface?.StopGuestUiAnimation;
			}
			return _StopGuestUiAnimationCache;
		}
		set
		{
			GetOrCreatePoco().StopGuestUiAnimation = value;
			_StopGuestUiAnimationInited = false;
		}
	}

	private IStopGuestUiAnimation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStopGuestUiAnimation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStopGuestUiAnimation_SetValue());
	}

	public static IStopGuestUiAnimation Create(Aki.TDConfigMgr.Action.Fb.IStopGuestUiAnimation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStopGuestUiAnimation
		{
			FbInstance = instance
		};
	}

	public static IStopGuestUiAnimation CreateFromSetValue(IStopGuestUiAnimation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStopGuestUiAnimation
		{
			PocoInterface = value
		};
	}

	public new IStopGuestUiAnimation_SetValue ToSetValue()
	{
		return new IStopGuestUiAnimation_SetValue
		{
			Type = Type,
			StopGuestUiAnimation = StopGuestUiAnimation
		};
	}
}
