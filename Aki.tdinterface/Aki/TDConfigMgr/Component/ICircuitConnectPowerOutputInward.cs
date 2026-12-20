using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectPowerOutputInward : ICircuitConnectPowerOutputDirectionBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICircuitConnectPowerOutputInward? FbInstance;

	protected new ICircuitConnectPowerOutputInward_SetValue? PocoInterface;

	public override ECircuitConnectPowerOutputDirection Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECircuitConnectPowerOutputDirection.Inward;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICircuitConnectPowerOutputInward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectPowerOutputInward_SetValue());
	}

	public static ICircuitConnectPowerOutputInward Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectPowerOutputInward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectPowerOutputInward
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectPowerOutputInward CreateFromSetValue(ICircuitConnectPowerOutputInward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectPowerOutputInward
		{
			PocoInterface = value
		};
	}

	public new ICircuitConnectPowerOutputInward_SetValue ToSetValue()
	{
		return new ICircuitConnectPowerOutputInward_SetValue
		{
			Type = Type
		};
	}
}
