using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectThreeRings : ICircuitConnectModeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICircuitConnectThreeRings? FbInstance;

	protected new ICircuitConnectThreeRings_SetValue? PocoInterface;

	public override ECircuitConnectMode Type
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

	private ICircuitConnectThreeRings_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircuitConnectThreeRings 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectThreeRings_SetValue());
	}

	public static ICircuitConnectThreeRings Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectThreeRings? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectThreeRings
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectThreeRings CreateFromSetValue(ICircuitConnectThreeRings_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectThreeRings
		{
			PocoInterface = value
		};
	}

	public new ICircuitConnectThreeRings_SetValue ToSetValue()
	{
		return new ICircuitConnectThreeRings_SetValue
		{
			Type = Type
		};
	}
}
