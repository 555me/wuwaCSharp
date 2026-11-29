using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class InfrActivityUpgradeInfrastructure : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.InfrActivityUpgradeInfrastructure? FbInstance;

	protected InfrActivityUpgradeInfrastructure_SetValue? PocoInterface;

	public virtual int Level
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Level;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Level;
		}
		set
		{
			GetOrCreatePoco().Level = value;
		}
	}

	private InfrActivityUpgradeInfrastructure_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("InfrActivityUpgradeInfrastructure 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new InfrActivityUpgradeInfrastructure_SetValue());
	}

	public static InfrActivityUpgradeInfrastructure Create(Aki.TDConfigMgr.Action.Fb.InfrActivityUpgradeInfrastructure? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new InfrActivityUpgradeInfrastructure
		{
			FbInstance = instance
		};
	}

	public static InfrActivityUpgradeInfrastructure CreateFromSetValue(InfrActivityUpgradeInfrastructure_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new InfrActivityUpgradeInfrastructure
		{
			PocoInterface = value
		};
	}

	public InfrActivityUpgradeInfrastructure_SetValue ToSetValue()
	{
		return new InfrActivityUpgradeInfrastructure_SetValue
		{
			Level = Level
		};
	}
}
