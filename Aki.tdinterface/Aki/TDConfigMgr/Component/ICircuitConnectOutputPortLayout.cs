using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectOutputPortLayout : ICircuitConnectLayoutBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ICircuitConnectOutputPortLayout? FbInstance;

	protected new ICircuitConnectOutputPortLayout_SetValue? PocoInterface;

	public override ECircuitConnectElementType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECircuitConnectElementType.Straight;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICircuitConnectOutputPortLayout_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircuitConnectOutputPortLayout 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectOutputPortLayout_SetValue());
	}

	public static ICircuitConnectOutputPortLayout Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectOutputPortLayout? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectOutputPortLayout
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectOutputPortLayout CreateFromSetValue(ICircuitConnectOutputPortLayout_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectOutputPortLayout
		{
			PocoInterface = value
		};
	}

	public new ICircuitConnectOutputPortLayout_SetValue ToSetValue()
	{
		return new ICircuitConnectOutputPortLayout_SetValue
		{
			Type = Type
		};
	}
}
