using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRefreshOnDeath : IRefreshConditionBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IRefreshOnDeath? FbInstance;

	protected new IRefreshOnDeath_SetValue? PocoInterface;

	public override ERewardDropType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERewardDropType.Death;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRefreshOnDeath_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRefreshOnDeath 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRefreshOnDeath_SetValue());
	}

	public static IRefreshOnDeath Create(Aki.TDConfigMgr.Component.Fb.IRefreshOnDeath? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRefreshOnDeath
		{
			FbInstance = instance
		};
	}

	public static IRefreshOnDeath CreateFromSetValue(IRefreshOnDeath_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRefreshOnDeath
		{
			PocoInterface = value
		};
	}

	public new IRefreshOnDeath_SetValue ToSetValue()
	{
		return new IRefreshOnDeath_SetValue
		{
			Type = Type
		};
	}
}
