using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class VehicleSetSpeedImmediately : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.VehicleSetSpeedImmediately? FbInstance;

	protected VehicleSetSpeedImmediately_SetValue? PocoInterface;

	public virtual ISetVehicleSpeedImmediatelyType SetSpeedConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SetSpeedConfig;
			}
			return PocoInterface?.SetSpeedConfig;
		}
		set
		{
			GetOrCreatePoco().SetSpeedConfig = value;
		}
	}

	private VehicleSetSpeedImmediately_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("VehicleSetSpeedImmediately 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new VehicleSetSpeedImmediately_SetValue());
	}

	public static VehicleSetSpeedImmediately Create(Aki.TDConfigMgr.Action.Fb.VehicleSetSpeedImmediately? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new VehicleSetSpeedImmediately
		{
			FbInstance = instance
		};
	}

	public static VehicleSetSpeedImmediately CreateFromSetValue(VehicleSetSpeedImmediately_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new VehicleSetSpeedImmediately
		{
			PocoInterface = value
		};
	}

	public VehicleSetSpeedImmediately_SetValue ToSetValue()
	{
		return new VehicleSetSpeedImmediately_SetValue
		{
			SetSpeedConfig = SetSpeedConfig
		};
	}
}
