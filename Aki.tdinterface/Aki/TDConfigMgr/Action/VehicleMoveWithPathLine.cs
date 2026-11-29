using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class VehicleMoveWithPathLine : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.VehicleMoveWithPathLine? FbInstance;

	protected VehicleMoveWithPathLine_SetValue? PocoInterface;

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

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual IVehicleControlType ControlType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ControlType;
			}
			return PocoInterface?.ControlType;
		}
		set
		{
			GetOrCreatePoco().ControlType = value;
		}
	}

	private VehicleMoveWithPathLine_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("VehicleMoveWithPathLine 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new VehicleMoveWithPathLine_SetValue());
	}

	public static VehicleMoveWithPathLine Create(Aki.TDConfigMgr.Action.Fb.VehicleMoveWithPathLine? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new VehicleMoveWithPathLine
		{
			FbInstance = instance
		};
	}

	public static VehicleMoveWithPathLine CreateFromSetValue(VehicleMoveWithPathLine_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new VehicleMoveWithPathLine
		{
			PocoInterface = value
		};
	}

	public VehicleMoveWithPathLine_SetValue ToSetValue()
	{
		return new VehicleMoveWithPathLine_SetValue
		{
			TargetVehicle = TargetVehicle,
			SplineEntityId = SplineEntityId,
			ControlType = ControlType
		};
	}
}
