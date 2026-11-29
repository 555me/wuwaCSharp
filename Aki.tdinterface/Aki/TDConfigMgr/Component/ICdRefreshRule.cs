using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICdRefreshRule : IRefreshRule
{
	protected new Aki.TDConfigMgr.Component.Fb.ICdRefreshRule? FbInstance;

	protected new ICdRefreshRule_SetValue? PocoInterface;

	public override ERefreshRule Type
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

	public virtual int Cd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Cd;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Cd;
		}
		set
		{
			GetOrCreatePoco().Cd = value;
		}
	}

	private ICdRefreshRule_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICdRefreshRule 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICdRefreshRule_SetValue());
	}

	public static ICdRefreshRule Create(Aki.TDConfigMgr.Component.Fb.ICdRefreshRule? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICdRefreshRule
		{
			FbInstance = instance
		};
	}

	public static ICdRefreshRule CreateFromSetValue(ICdRefreshRule_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICdRefreshRule
		{
			PocoInterface = value
		};
	}

	public new ICdRefreshRule_SetValue ToSetValue()
	{
		return new ICdRefreshRule_SetValue
		{
			Type = Type,
			Cd = Cd
		};
	}
}
