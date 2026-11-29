using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITurntableConnectorGameplayBase
{
	protected Aki.TDConfigMgr.Component.Fb.ITurntableConnectorGameplayBase? FbInstance;

	protected ITurntableConnectorGameplayBase_SetValue? PocoInterface;

	public virtual ETurntableConnectorGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETurntableConnectorGameplayType.CircuitConnect;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITurntableConnectorGameplayBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITurntableConnectorGameplayBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITurntableConnectorGameplayBase_SetValue());
	}

	public static ITurntableConnectorGameplayBase Create(Aki.TDConfigMgr.Component.Fb.ITurntableConnectorGameplayBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITurntableConnectorGameplayBase
		{
			FbInstance = instance
		};
	}

	public static ITurntableConnectorGameplayBase CreateFromSetValue(ITurntableConnectorGameplayBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITurntableConnectorGameplayBase
		{
			PocoInterface = value
		};
	}

	public ITurntableConnectorGameplayBase_SetValue ToSetValue()
	{
		return new ITurntableConnectorGameplayBase_SetValue
		{
			Type = Type
		};
	}
}
