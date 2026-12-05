using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehicleEnteringTarget
{
	protected Aki.TDConfigMgr.Action.Fb.IVehicleEnteringTarget? FbInstance;

	protected IVehicleEnteringTarget_SetValue? PocoInterface;

	public virtual EVehicleEnteringTarget Type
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

	public virtual int? TargetVehicle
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

	private IVehicleEnteringTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleEnteringTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleEnteringTarget_SetValue());
	}

	public static IVehicleEnteringTarget Create(Aki.TDConfigMgr.Action.Fb.IVehicleEnteringTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleEnteringTarget
		{
			FbInstance = instance
		};
	}

	public static IVehicleEnteringTarget CreateFromSetValue(IVehicleEnteringTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleEnteringTarget
		{
			PocoInterface = value
		};
	}

	public IVehicleEnteringTarget_SetValue ToSetValue()
	{
		return new IVehicleEnteringTarget_SetValue
		{
			Type = Type,
			TargetVehicle = TargetVehicle
		};
	}
}
