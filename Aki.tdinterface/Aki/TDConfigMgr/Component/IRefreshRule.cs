using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRefreshRule
{
	protected Aki.TDConfigMgr.Component.Fb.IRefreshRule? FbInstance;

	protected IRefreshRule_SetValue? PocoInterface;

	public virtual ERefreshRule Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERefreshRule.CD;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRefreshRule_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRefreshRule 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRefreshRule_SetValue());
	}

	public static IRefreshRule Create(Aki.TDConfigMgr.Component.Fb.IRefreshRule? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRefreshRule
		{
			FbInstance = instance
		};
	}

	public static IRefreshRule CreateFromSetValue(IRefreshRule_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRefreshRule
		{
			PocoInterface = value
		};
	}

	public IRefreshRule_SetValue ToSetValue()
	{
		return new IRefreshRule_SetValue
		{
			Type = Type
		};
	}
}
