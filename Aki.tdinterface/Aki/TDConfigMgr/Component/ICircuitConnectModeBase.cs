using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectModeBase
{
	protected Aki.TDConfigMgr.Component.Fb.ICircuitConnectModeBase? FbInstance;

	protected ICircuitConnectModeBase_SetValue? PocoInterface;

	public virtual ECircuitConnectMode Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECircuitConnectMode.TwoRings;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICircuitConnectModeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircuitConnectModeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectModeBase_SetValue());
	}

	public static ICircuitConnectModeBase Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectModeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectModeBase
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectModeBase CreateFromSetValue(ICircuitConnectModeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectModeBase
		{
			PocoInterface = value
		};
	}

	public ICircuitConnectModeBase_SetValue ToSetValue()
	{
		return new ICircuitConnectModeBase_SetValue
		{
			Type = Type
		};
	}
}
