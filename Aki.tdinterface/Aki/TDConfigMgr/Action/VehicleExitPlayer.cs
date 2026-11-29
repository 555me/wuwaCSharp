using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class VehicleExitPlayer : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.VehicleExitPlayer? FbInstance;

	protected VehicleExitPlayer_SetValue? PocoInterface;

	public virtual bool? DestroyVehicle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DestroyVehicle;
			}
			return PocoInterface?.DestroyVehicle;
		}
		set
		{
			GetOrCreatePoco().DestroyVehicle = value;
		}
	}

	public virtual IExitVehicleType ExitType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExitType;
			}
			return PocoInterface?.ExitType;
		}
		set
		{
			GetOrCreatePoco().ExitType = value;
		}
	}

	private VehicleExitPlayer_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("VehicleExitPlayer 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new VehicleExitPlayer_SetValue());
	}

	public static VehicleExitPlayer Create(Aki.TDConfigMgr.Action.Fb.VehicleExitPlayer? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new VehicleExitPlayer
		{
			FbInstance = instance
		};
	}

	public static VehicleExitPlayer CreateFromSetValue(VehicleExitPlayer_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new VehicleExitPlayer
		{
			PocoInterface = value
		};
	}

	public VehicleExitPlayer_SetValue ToSetValue()
	{
		return new VehicleExitPlayer_SetValue
		{
			DestroyVehicle = DestroyVehicle,
			ExitType = ExitType
		};
	}
}
