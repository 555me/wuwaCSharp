using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectPowerOutputDirectionBase
{
	protected Aki.TDConfigMgr.Component.Fb.ICircuitConnectPowerOutputDirectionBase? FbInstance;

	protected ICircuitConnectPowerOutputDirectionBase_SetValue? PocoInterface;

	public virtual ECircuitConnectPowerOutputDirection Type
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

	private ICircuitConnectPowerOutputDirectionBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectPowerOutputDirectionBase_SetValue());
	}

	public static ICircuitConnectPowerOutputDirectionBase Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectPowerOutputDirectionBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectPowerOutputDirectionBase
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectPowerOutputDirectionBase CreateFromSetValue(ICircuitConnectPowerOutputDirectionBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectPowerOutputDirectionBase
		{
			PocoInterface = value
		};
	}

	public ICircuitConnectPowerOutputDirectionBase_SetValue ToSetValue()
	{
		return new ICircuitConnectPowerOutputDirectionBase_SetValue
		{
			Type = Type
		};
	}
}
