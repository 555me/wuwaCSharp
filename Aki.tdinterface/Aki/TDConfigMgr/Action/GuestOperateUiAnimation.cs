using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class GuestOperateUiAnimation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.GuestOperateUiAnimation? FbInstance;

	protected GuestOperateUiAnimation_SetValue? PocoInterface;

	public virtual IGuestOperateUiAnimationType UiAnimationConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiAnimationConfig;
			}
			return PocoInterface?.UiAnimationConfig;
		}
		set
		{
			GetOrCreatePoco().UiAnimationConfig = value;
		}
	}

	private GuestOperateUiAnimation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("GuestOperateUiAnimation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new GuestOperateUiAnimation_SetValue());
	}

	public static GuestOperateUiAnimation Create(Aki.TDConfigMgr.Action.Fb.GuestOperateUiAnimation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new GuestOperateUiAnimation
		{
			FbInstance = instance
		};
	}

	public static GuestOperateUiAnimation CreateFromSetValue(GuestOperateUiAnimation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new GuestOperateUiAnimation
		{
			PocoInterface = value
		};
	}

	public GuestOperateUiAnimation_SetValue ToSetValue()
	{
		return new GuestOperateUiAnimation_SetValue
		{
			UiAnimationConfig = UiAnimationConfig
		};
	}
}
