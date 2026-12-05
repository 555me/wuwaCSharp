using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStopGuestUiAnimationType
{
	protected Aki.TDConfigMgr.Action.Fb.IStopGuestUiAnimationType? FbInstance;

	protected IStopGuestUiAnimationType_SetValue? PocoInterface;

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

	private IStopGuestUiAnimationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStopGuestUiAnimationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStopGuestUiAnimationType_SetValue());
	}

	public static IStopGuestUiAnimationType Create(Aki.TDConfigMgr.Action.Fb.IStopGuestUiAnimationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStopGuestUiAnimationType
		{
			FbInstance = instance
		};
	}

	public static IStopGuestUiAnimationType CreateFromSetValue(IStopGuestUiAnimationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStopGuestUiAnimationType
		{
			PocoInterface = value
		};
	}

	public IStopGuestUiAnimationType_SetValue ToSetValue()
	{
		return new IStopGuestUiAnimationType_SetValue
		{
			Type = Type
		};
	}
}
