using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class VehicleExitNpc : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.VehicleExitNpc? FbInstance;

	protected VehicleExitNpc_SetValue? PocoInterface;

	public virtual int TargetNpc
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetNpc;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TargetNpc;
		}
		set
		{
			GetOrCreatePoco().TargetNpc = value;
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

	private VehicleExitNpc_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("VehicleExitNpc 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new VehicleExitNpc_SetValue());
	}

	public static VehicleExitNpc Create(Aki.TDConfigMgr.Action.Fb.VehicleExitNpc? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new VehicleExitNpc
		{
			FbInstance = instance
		};
	}

	public static VehicleExitNpc CreateFromSetValue(VehicleExitNpc_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new VehicleExitNpc
		{
			PocoInterface = value
		};
	}

	public VehicleExitNpc_SetValue ToSetValue()
	{
		return new VehicleExitNpc_SetValue
		{
			TargetNpc = TargetNpc,
			ExitType = ExitType
		};
	}
}
