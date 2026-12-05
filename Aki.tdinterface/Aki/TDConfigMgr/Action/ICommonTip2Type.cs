using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTip2Type
{
	protected Aki.TDConfigMgr.Action.Fb.ICommonTip2Type? FbInstance;

	protected ICommonTip2Type_SetValue? PocoInterface;

	public virtual ECommonTip2Type Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonTip2Type.PrepareCountdown;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICommonTip2Type_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTip2Type 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTip2Type_SetValue());
	}

	public static ICommonTip2Type Create(Aki.TDConfigMgr.Action.Fb.ICommonTip2Type? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTip2Type
		{
			FbInstance = instance
		};
	}

	public static ICommonTip2Type CreateFromSetValue(ICommonTip2Type_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTip2Type
		{
			PocoInterface = value
		};
	}

	public ICommonTip2Type_SetValue ToSetValue()
	{
		return new ICommonTip2Type_SetValue
		{
			Type = Type
		};
	}
}
