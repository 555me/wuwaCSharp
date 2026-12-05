using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractEntityPartBindBase
{
	protected Aki.TDConfigMgr.Component.Fb.IInteractEntityPartBindBase? FbInstance;

	protected IInteractEntityPartBindBase_SetValue? PocoInterface;

	public virtual EInteractEntityPartBindType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractEntityPartBindType.Prefab;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInteractEntityPartBindBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractEntityPartBindBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractEntityPartBindBase_SetValue());
	}

	public static IInteractEntityPartBindBase Create(Aki.TDConfigMgr.Component.Fb.IInteractEntityPartBindBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractEntityPartBindBase
		{
			FbInstance = instance
		};
	}

	public static IInteractEntityPartBindBase CreateFromSetValue(IInteractEntityPartBindBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractEntityPartBindBase
		{
			PocoInterface = value
		};
	}

	public IInteractEntityPartBindBase_SetValue ToSetValue()
	{
		return new IInteractEntityPartBindBase_SetValue
		{
			Type = Type
		};
	}
}
