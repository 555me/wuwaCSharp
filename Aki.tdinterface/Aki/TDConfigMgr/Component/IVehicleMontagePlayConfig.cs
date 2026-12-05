using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IVehicleMontagePlayConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IVehicleMontagePlayConfig? FbInstance;

	protected IVehicleMontagePlayConfig_SetValue? PocoInterface;

	public virtual float MinMontageSpeedFactor
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinMontageSpeedFactor;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MinMontageSpeedFactor;
		}
		set
		{
			GetOrCreatePoco().MinMontageSpeedFactor = value;
		}
	}

	public virtual float MaxMontageSpeedFactor
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxMontageSpeedFactor;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxMontageSpeedFactor;
		}
		set
		{
			GetOrCreatePoco().MaxMontageSpeedFactor = value;
		}
	}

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

	public virtual string TargetState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.TargetState;
		}
		set
		{
			GetOrCreatePoco().TargetState = value;
		}
	}

	private IVehicleMontagePlayConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleMontagePlayConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleMontagePlayConfig_SetValue());
	}

	public static IVehicleMontagePlayConfig Create(Aki.TDConfigMgr.Component.Fb.IVehicleMontagePlayConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleMontagePlayConfig
		{
			FbInstance = instance
		};
	}

	public static IVehicleMontagePlayConfig CreateFromSetValue(IVehicleMontagePlayConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleMontagePlayConfig
		{
			PocoInterface = value
		};
	}

	public IVehicleMontagePlayConfig_SetValue ToSetValue()
	{
		return new IVehicleMontagePlayConfig_SetValue
		{
			MinMontageSpeedFactor = MinMontageSpeedFactor,
			MaxMontageSpeedFactor = MaxMontageSpeedFactor,
			MinVehicleSpeed = MinVehicleSpeed,
			MaxVehicleSpeed = MaxVehicleSpeed,
			TargetState = TargetState
		};
	}
}
