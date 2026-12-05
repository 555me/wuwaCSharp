using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAppointedVehicle : ITargetVehicle
{
	protected new Aki.TDConfigMgr.Action.Fb.IAppointedVehicle? FbInstance;

	protected new IAppointedVehicle_SetValue? PocoInterface;

	public override ETargetVehicle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetVehicle.Current;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int VehicleId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VehicleId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.VehicleId;
		}
		set
		{
			GetOrCreatePoco().VehicleId = value;
		}
	}

	private IAppointedVehicle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAppointedVehicle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAppointedVehicle_SetValue());
	}

	public static IAppointedVehicle Create(Aki.TDConfigMgr.Action.Fb.IAppointedVehicle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAppointedVehicle
		{
			FbInstance = instance
		};
	}

	public static IAppointedVehicle CreateFromSetValue(IAppointedVehicle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAppointedVehicle
		{
			PocoInterface = value
		};
	}

	public new IAppointedVehicle_SetValue ToSetValue()
	{
		return new IAppointedVehicle_SetValue
		{
			Type = Type,
			VehicleId = VehicleId
		};
	}
}
