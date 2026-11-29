using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISpeedEffectConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ISpeedEffectConfig? FbInstance;

	protected ISpeedEffectConfig_SetValue? PocoInterface;

	public virtual float MinVehicleSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinVehicleSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MinVehicleSpeed;
		}
		set
		{
			GetOrCreatePoco().MinVehicleSpeed = value;
		}
	}

	public virtual float MaxVehicleSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxVehicleSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxVehicleSpeed;
		}
		set
		{
			GetOrCreatePoco().MaxVehicleSpeed = value;
		}
	}

	public virtual List<long> GameplayCueIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GameplayCueIds;
			}
			return PocoInterface?.GameplayCueIds;
		}
		set
		{
			GetOrCreatePoco().GameplayCueIds = value;
		}
	}

	private ISpeedEffectConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpeedEffectConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpeedEffectConfig_SetValue());
	}

	public static ISpeedEffectConfig Create(Aki.TDConfigMgr.Component.Fb.ISpeedEffectConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpeedEffectConfig
		{
			FbInstance = instance
		};
	}

	public static ISpeedEffectConfig CreateFromSetValue(ISpeedEffectConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpeedEffectConfig
		{
			PocoInterface = value
		};
	}

	public ISpeedEffectConfig_SetValue ToSetValue()
	{
		return new ISpeedEffectConfig_SetValue
		{
			MinVehicleSpeed = MinVehicleSpeed,
			MaxVehicleSpeed = MaxVehicleSpeed,
			GameplayCueIds = GameplayCueIds
		};
	}
}
