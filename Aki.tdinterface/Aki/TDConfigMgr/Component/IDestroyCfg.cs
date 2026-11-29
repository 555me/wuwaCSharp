using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDestroyCfg
{
	protected Aki.TDConfigMgr.Component.Fb.IDestroyCfg? FbInstance;

	protected IDestroyCfg_SetValue? PocoInterface;

	public virtual List<ITeleControlDestroyCondition> Conditions
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Conditions;
			}
			return PocoInterface?.Conditions;
		}
		set
		{
			GetOrCreatePoco().Conditions = value;
		}
	}

	public virtual bool? StopPhysicAfterDestroyed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StopPhysicAfterDestroyed;
			}
			return PocoInterface?.StopPhysicAfterDestroyed;
		}
		set
		{
			GetOrCreatePoco().StopPhysicAfterDestroyed = value;
		}
	}

	private IDestroyCfg_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDestroyCfg 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDestroyCfg_SetValue());
	}

	public static IDestroyCfg Create(Aki.TDConfigMgr.Component.Fb.IDestroyCfg? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDestroyCfg
		{
			FbInstance = instance
		};
	}

	public static IDestroyCfg CreateFromSetValue(IDestroyCfg_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDestroyCfg
		{
			PocoInterface = value
		};
	}

	public IDestroyCfg_SetValue ToSetValue()
	{
		return new IDestroyCfg_SetValue
		{
			Conditions = Conditions,
			StopPhysicAfterDestroyed = StopPhysicAfterDestroyed
		};
	}
}
