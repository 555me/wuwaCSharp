using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehicleEnteringPlayerTarget : IVehicleEnteringTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.IVehicleEnteringPlayerTarget? FbInstance;

	protected new IVehicleEnteringPlayerTarget_SetValue? PocoInterface;

	public override EVehicleEnteringTarget Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVehicleEnteringTarget.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public override int? TargetVehicle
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

	private IVehicleEnteringPlayerTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleEnteringPlayerTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleEnteringPlayerTarget_SetValue());
	}

	public static IVehicleEnteringPlayerTarget Create(Aki.TDConfigMgr.Action.Fb.IVehicleEnteringPlayerTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleEnteringPlayerTarget
		{
			FbInstance = instance
		};
	}

	public static IVehicleEnteringPlayerTarget CreateFromSetValue(IVehicleEnteringPlayerTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleEnteringPlayerTarget
		{
			PocoInterface = value
		};
	}

	public new IVehicleEnteringPlayerTarget_SetValue ToSetValue()
	{
		return new IVehicleEnteringPlayerTarget_SetValue
		{
			Type = Type,
			TargetVehicle = TargetVehicle
		};
	}
}
