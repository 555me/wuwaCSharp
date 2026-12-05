using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILookAtTargetBase
{
	protected Aki.TDConfigMgr.Component.Fb.ILookAtTargetBase? FbInstance;

	protected ILookAtTargetBase_SetValue? PocoInterface;

	public virtual ELookAtTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELookAtTargetType.Entity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILookAtTargetBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILookAtTargetBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILookAtTargetBase_SetValue());
	}

	public static ILookAtTargetBase Create(Aki.TDConfigMgr.Component.Fb.ILookAtTargetBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILookAtTargetBase
		{
			FbInstance = instance
		};
	}

	public static ILookAtTargetBase CreateFromSetValue(ILookAtTargetBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILookAtTargetBase
		{
			PocoInterface = value
		};
	}

	public ILookAtTargetBase_SetValue ToSetValue()
	{
		return new ILookAtTargetBase_SetValue
		{
			Type = Type
		};
	}
}
