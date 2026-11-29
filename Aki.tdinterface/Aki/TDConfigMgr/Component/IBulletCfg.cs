using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBulletCfg
{
	protected Aki.TDConfigMgr.Component.Fb.IBulletCfg? FbInstance;

	protected IBulletCfg_SetValue? PocoInterface;

	public virtual List<IBulletCreateCondition> CreateConditions
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CreateConditions;
			}
			return PocoInterface?.CreateConditions;
		}
		set
		{
			GetOrCreatePoco().CreateConditions = value;
		}
	}

	private IBulletCfg_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBulletCfg 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBulletCfg_SetValue());
	}

	public static IBulletCfg Create(Aki.TDConfigMgr.Component.Fb.IBulletCfg? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBulletCfg
		{
			FbInstance = instance
		};
	}

	public static IBulletCfg CreateFromSetValue(IBulletCfg_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBulletCfg
		{
			PocoInterface = value
		};
	}

	public IBulletCfg_SetValue ToSetValue()
	{
		return new IBulletCfg_SetValue
		{
			CreateConditions = CreateConditions
		};
	}
}
