using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectTwoRings : ICircuitConnectModeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICircuitConnectTwoRings? FbInstance;

	protected new ICircuitConnectTwoRings_SetValue? PocoInterface;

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

	private ICircuitConnectTwoRings_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircuitConnectTwoRings 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectTwoRings_SetValue());
	}

	public static ICircuitConnectTwoRings Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectTwoRings? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectTwoRings
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectTwoRings CreateFromSetValue(ICircuitConnectTwoRings_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectTwoRings
		{
			PocoInterface = value
		};
	}

	public new ICircuitConnectTwoRings_SetValue ToSetValue()
	{
		return new ICircuitConnectTwoRings_SetValue
		{
			Type = Type
		};
	}
}
