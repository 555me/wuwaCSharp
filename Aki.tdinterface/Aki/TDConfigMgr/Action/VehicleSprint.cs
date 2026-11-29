using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class VehicleSprint : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.VehicleSprint? FbInstance;

	protected VehicleSprint_SetValue? PocoInterface;

	public virtual ITargetVehicle TargetVehicle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetVehicle;
			}
			return PocoInterface?.TargetVehicle;
		}
		set
		{
			GetOrCreatePoco().TargetVehicle = value;
		}
	}

	private VehicleSprint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("VehicleSprint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new VehicleSprint_SetValue());
	}

	public static VehicleSprint Create(Aki.TDConfigMgr.Action.Fb.VehicleSprint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new VehicleSprint
		{
			FbInstance = instance
		};
	}

	public static VehicleSprint CreateFromSetValue(VehicleSprint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new VehicleSprint
		{
			PocoInterface = value
		};
	}

	public VehicleSprint_SetValue ToSetValue()
	{
		return new VehicleSprint_SetValue
		{
			TargetVehicle = TargetVehicle
		};
	}
}
