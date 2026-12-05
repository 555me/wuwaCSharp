using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractStyleBase
{
	protected Aki.TDConfigMgr.Component.Fb.IInteractStyleBase? FbInstance;

	protected IInteractStyleBase_SetValue? PocoInterface;

	public virtual EInteractStyleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInteractStyleType.Panorama;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInteractStyleBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractStyleBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractStyleBase_SetValue());
	}

	public static IInteractStyleBase Create(Aki.TDConfigMgr.Component.Fb.IInteractStyleBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractStyleBase
		{
			FbInstance = instance
		};
	}

	public static IInteractStyleBase CreateFromSetValue(IInteractStyleBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractStyleBase
		{
			PocoInterface = value
		};
	}

	public IInteractStyleBase_SetValue ToSetValue()
	{
		return new IInteractStyleBase_SetValue
		{
			Type = Type
		};
	}
}
