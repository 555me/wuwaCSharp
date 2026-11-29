using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICircuitConnectLayoutBase
{
	protected Aki.TDConfigMgr.Component.Fb.ICircuitConnectLayoutBase? FbInstance;

	protected ICircuitConnectLayoutBase_SetValue? PocoInterface;

	public virtual ECircuitConnectElementType Type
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

	private ICircuitConnectLayoutBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICircuitConnectLayoutBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICircuitConnectLayoutBase_SetValue());
	}

	public static ICircuitConnectLayoutBase Create(Aki.TDConfigMgr.Component.Fb.ICircuitConnectLayoutBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICircuitConnectLayoutBase
		{
			FbInstance = instance
		};
	}

	public static ICircuitConnectLayoutBase CreateFromSetValue(ICircuitConnectLayoutBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICircuitConnectLayoutBase
		{
			PocoInterface = value
		};
	}

	public ICircuitConnectLayoutBase_SetValue ToSetValue()
	{
		return new ICircuitConnectLayoutBase_SetValue
		{
			Type = Type
		};
	}
}
