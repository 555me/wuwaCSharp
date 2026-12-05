using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRoadNetworkNavigationTarget
{
	protected Aki.TDConfigMgr.Action.Fb.IRoadNetworkNavigationTarget? FbInstance;

	protected IRoadNetworkNavigationTarget_SetValue? PocoInterface;

	public virtual ERoadNetworkNavigationTarget Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERoadNetworkNavigationTarget.SceneItem;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRoadNetworkNavigationTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoadNetworkNavigationTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoadNetworkNavigationTarget_SetValue());
	}

	public static IRoadNetworkNavigationTarget Create(Aki.TDConfigMgr.Action.Fb.IRoadNetworkNavigationTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoadNetworkNavigationTarget
		{
			FbInstance = instance
		};
	}

	public static IRoadNetworkNavigationTarget CreateFromSetValue(IRoadNetworkNavigationTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoadNetworkNavigationTarget
		{
			PocoInterface = value
		};
	}

	public IRoadNetworkNavigationTarget_SetValue ToSetValue()
	{
		return new IRoadNetworkNavigationTarget_SetValue
		{
			Type = Type
		};
	}
}
