using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDeadeyeEnergyConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IDeadeyeEnergyConfig? FbInstance;

	protected IDeadeyeEnergyConfig_SetValue? PocoInterface;

	public virtual int MaxEnergy
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxEnergy;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxEnergy;
		}
		set
		{
			GetOrCreatePoco().MaxEnergy = value;
		}
	}

	public virtual int BulletConsumption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BulletConsumption;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BulletConsumption;
		}
		set
		{
			GetOrCreatePoco().BulletConsumption = value;
		}
	}

	public virtual int TimeConsumption
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeConsumption;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TimeConsumption;
		}
		set
		{
			GetOrCreatePoco().TimeConsumption = value;
		}
	}

	private IDeadeyeEnergyConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDeadeyeEnergyConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDeadeyeEnergyConfig_SetValue());
	}

	public static IDeadeyeEnergyConfig Create(Aki.TDConfigMgr.Action.Fb.IDeadeyeEnergyConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDeadeyeEnergyConfig
		{
			FbInstance = instance
		};
	}

	public static IDeadeyeEnergyConfig CreateFromSetValue(IDeadeyeEnergyConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDeadeyeEnergyConfig
		{
			PocoInterface = value
		};
	}

	public IDeadeyeEnergyConfig_SetValue ToSetValue()
	{
		return new IDeadeyeEnergyConfig_SetValue
		{
			MaxEnergy = MaxEnergy,
			BulletConsumption = BulletConsumption,
			TimeConsumption = TimeConsumption
		};
	}
}
