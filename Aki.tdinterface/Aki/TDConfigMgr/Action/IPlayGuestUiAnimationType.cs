using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayGuestUiAnimationType
{
	protected Aki.TDConfigMgr.Action.Fb.IPlayGuestUiAnimationType? FbInstance;

	protected IPlayGuestUiAnimationType_SetValue? PocoInterface;

	public virtual EGuestUiAnimationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGuestUiAnimationType.GuestCartethyia;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPlayGuestUiAnimationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayGuestUiAnimationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayGuestUiAnimationType_SetValue());
	}

	public static IPlayGuestUiAnimationType Create(Aki.TDConfigMgr.Action.Fb.IPlayGuestUiAnimationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayGuestUiAnimationType
		{
			FbInstance = instance
		};
	}

	public static IPlayGuestUiAnimationType CreateFromSetValue(IPlayGuestUiAnimationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayGuestUiAnimationType
		{
			PocoInterface = value
		};
	}

	public IPlayGuestUiAnimationType_SetValue ToSetValue()
	{
		return new IPlayGuestUiAnimationType_SetValue
		{
			Type = Type
		};
	}
}
