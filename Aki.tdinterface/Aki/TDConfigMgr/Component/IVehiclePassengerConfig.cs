using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IVehiclePassengerConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IVehiclePassengerConfig? FbInstance;

	protected IVehiclePassengerConfig_SetValue? PocoInterface;

	public virtual int PassengerNpc
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PassengerNpc;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.PassengerNpc;
		}
		set
		{
			GetOrCreatePoco().PassengerNpc = value;
		}
	}

	public virtual int Seat
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Seat;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Seat;
		}
		set
		{
			GetOrCreatePoco().Seat = value;
		}
	}

	private IVehiclePassengerConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehiclePassengerConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehiclePassengerConfig_SetValue());
	}

	public static IVehiclePassengerConfig Create(Aki.TDConfigMgr.Component.Fb.IVehiclePassengerConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehiclePassengerConfig
		{
			FbInstance = instance
		};
	}

	public static IVehiclePassengerConfig CreateFromSetValue(IVehiclePassengerConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehiclePassengerConfig
		{
			PocoInterface = value
		};
	}

	public IVehiclePassengerConfig_SetValue ToSetValue()
	{
		return new IVehiclePassengerConfig_SetValue
		{
			PassengerNpc = PassengerNpc,
			Seat = Seat
		};
	}
}
