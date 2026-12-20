using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehicleNewSplineStopTarget : INewSplineStopTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.IVehicleNewSplineStopTarget? FbInstance;

	protected new IVehicleNewSplineStopTarget_SetValue? PocoInterface;

	public override ENewSplineMoveTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ENewSplineMoveTargetType.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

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

	private IVehicleNewSplineStopTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleNewSplineStopTarget_SetValue());
	}

	public static IVehicleNewSplineStopTarget Create(Aki.TDConfigMgr.Action.Fb.IVehicleNewSplineStopTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleNewSplineStopTarget
		{
			FbInstance = instance
		};
	}

	public static IVehicleNewSplineStopTarget CreateFromSetValue(IVehicleNewSplineStopTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleNewSplineStopTarget
		{
			PocoInterface = value
		};
	}

	public new IVehicleNewSplineStopTarget_SetValue ToSetValue()
	{
		return new IVehicleNewSplineStopTarget_SetValue
		{
			Type = Type,
			TargetVehicle = TargetVehicle
		};
	}
}
