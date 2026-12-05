using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExitVehicleSeatStandUp : IExitVehicleType
{
	protected new Aki.TDConfigMgr.Action.Fb.IExitVehicleSeatStandUp? FbInstance;

	protected new IExitVehicleSeatStandUp_SetValue? PocoInterface;

	public override EExitVehicleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExitVehicleType.Launch;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IExitVehicleSeatStandUp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExitVehicleSeatStandUp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExitVehicleSeatStandUp_SetValue());
	}

	public static IExitVehicleSeatStandUp Create(Aki.TDConfigMgr.Action.Fb.IExitVehicleSeatStandUp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExitVehicleSeatStandUp
		{
			FbInstance = instance
		};
	}

	public static IExitVehicleSeatStandUp CreateFromSetValue(IExitVehicleSeatStandUp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExitVehicleSeatStandUp
		{
			PocoInterface = value
		};
	}

	public new IExitVehicleSeatStandUp_SetValue ToSetValue()
	{
		return new IExitVehicleSeatStandUp_SetValue
		{
			Type = Type
		};
	}
}
