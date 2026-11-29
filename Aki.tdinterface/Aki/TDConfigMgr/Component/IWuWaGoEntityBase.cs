using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoEntityBase
{
	protected Aki.TDConfigMgr.Component.Fb.IWuWaGoEntityBase? FbInstance;

	protected IWuWaGoEntityBase_SetValue? PocoInterface;

	public virtual EWuWaGoEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IWuWaGoEntityBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoEntityBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoEntityBase_SetValue());
	}

	public static IWuWaGoEntityBase Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoEntityBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoEntityBase
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoEntityBase CreateFromSetValue(IWuWaGoEntityBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoEntityBase
		{
			PocoInterface = value
		};
	}

	public IWuWaGoEntityBase_SetValue ToSetValue()
	{
		return new IWuWaGoEntityBase_SetValue
		{
			Type = Type
		};
	}
}
