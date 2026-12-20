using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExitVehicleLaunch : IExitVehicleType
{
	protected new Aki.TDConfigMgr.Action.Fb.IExitVehicleLaunch? FbInstance;

	protected new IExitVehicleLaunch_SetValue? PocoInterface;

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

	private IExitVehicleLaunch_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IExitVehicleLaunch_SetValue());
	}

	public static IExitVehicleLaunch Create(Aki.TDConfigMgr.Action.Fb.IExitVehicleLaunch? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExitVehicleLaunch
		{
			FbInstance = instance
		};
	}

	public static IExitVehicleLaunch CreateFromSetValue(IExitVehicleLaunch_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExitVehicleLaunch
		{
			PocoInterface = value
		};
	}

	public new IExitVehicleLaunch_SetValue ToSetValue()
	{
		return new IExitVehicleLaunch_SetValue
		{
			Type = Type
		};
	}
}
