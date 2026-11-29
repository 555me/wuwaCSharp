using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGuestOperateUiAnimationType
{
	protected Aki.TDConfigMgr.Action.Fb.IGuestOperateUiAnimationType? FbInstance;

	protected IGuestOperateUiAnimationType_SetValue? PocoInterface;

	public virtual EGuestOperateUiAnimation Type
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

	private IGuestOperateUiAnimationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGuestOperateUiAnimationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGuestOperateUiAnimationType_SetValue());
	}

	public static IGuestOperateUiAnimationType Create(Aki.TDConfigMgr.Action.Fb.IGuestOperateUiAnimationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGuestOperateUiAnimationType
		{
			FbInstance = instance
		};
	}

	public static IGuestOperateUiAnimationType CreateFromSetValue(IGuestOperateUiAnimationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGuestOperateUiAnimationType
		{
			PocoInterface = value
		};
	}

	public IGuestOperateUiAnimationType_SetValue ToSetValue()
	{
		return new IGuestOperateUiAnimationType_SetValue
		{
			Type = Type
		};
	}
}
