using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRoadNetworkNavigationType
{
	protected Aki.TDConfigMgr.Component.Fb.IRoadNetworkNavigationType? FbInstance;

	protected IRoadNetworkNavigationType_SetValue? PocoInterface;

	public virtual ERoadNetworkNavigationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERoadNetworkNavigationType.Traffic;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRoadNetworkNavigationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRoadNetworkNavigationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRoadNetworkNavigationType_SetValue());
	}

	public static IRoadNetworkNavigationType Create(Aki.TDConfigMgr.Component.Fb.IRoadNetworkNavigationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRoadNetworkNavigationType
		{
			FbInstance = instance
		};
	}

	public static IRoadNetworkNavigationType CreateFromSetValue(IRoadNetworkNavigationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRoadNetworkNavigationType
		{
			PocoInterface = value
		};
	}

	public IRoadNetworkNavigationType_SetValue ToSetValue()
	{
		return new IRoadNetworkNavigationType_SetValue
		{
			Type = Type
		};
	}
}
