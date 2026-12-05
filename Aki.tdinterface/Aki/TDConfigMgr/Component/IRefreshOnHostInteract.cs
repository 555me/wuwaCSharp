using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRefreshOnHostInteract : IRefreshConditionBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IRefreshOnHostInteract? FbInstance;

	protected new IRefreshOnHostInteract_SetValue? PocoInterface;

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

	private IRefreshOnHostInteract_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRefreshOnHostInteract 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRefreshOnHostInteract_SetValue());
	}

	public static IRefreshOnHostInteract Create(Aki.TDConfigMgr.Component.Fb.IRefreshOnHostInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRefreshOnHostInteract
		{
			FbInstance = instance
		};
	}

	public static IRefreshOnHostInteract CreateFromSetValue(IRefreshOnHostInteract_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRefreshOnHostInteract
		{
			PocoInterface = value
		};
	}

	public new IRefreshOnHostInteract_SetValue ToSetValue()
	{
		return new IRefreshOnHostInteract_SetValue
		{
			Type = Type
		};
	}
}
