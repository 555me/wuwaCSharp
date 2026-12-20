using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectPowerOutputOutward : ICircuitConnectPowerOutputDirectionBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICircuitConnectPowerOutputOutward? FbInstance;

	protected new ICircuitConnectPowerOutputOutward_SetValue? PocoInterface;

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

	private ICircuitConnectPowerOutputOutward_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectPowerOutputOutward_SetValue());
	}

	public static ICircuitConnectPowerOutputOutward Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectPowerOutputOutward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectPowerOutputOutward
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectPowerOutputOutward CreateFromSetValue(ICircuitConnectPowerOutputOutward_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectPowerOutputOutward
		{
			PocoInterface = value
		};
	}

	public new ICircuitConnectPowerOutputOutward_SetValue ToSetValue()
	{
		return new ICircuitConnectPowerOutputOutward_SetValue
		{
			Type = Type
		};
	}
}
