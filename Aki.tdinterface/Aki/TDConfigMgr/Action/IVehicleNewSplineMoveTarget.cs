using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehicleNewSplineMoveTarget : INewSplineMoveTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.IVehicleNewSplineMoveTarget? FbInstance;

	protected new IVehicleNewSplineMoveTarget_SetValue? PocoInterface;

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

	public virtual bool? IsLookDir
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLookDir;
			}
			return PocoInterface?.IsLookDir;
		}
		set
		{
			GetOrCreatePoco().IsLookDir = value;
		}
	}

	private IVehicleNewSplineMoveTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleNewSplineMoveTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleNewSplineMoveTarget_SetValue());
	}

	public static IVehicleNewSplineMoveTarget Create(Aki.TDConfigMgr.Action.Fb.IVehicleNewSplineMoveTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleNewSplineMoveTarget
		{
			FbInstance = instance
		};
	}

	public static IVehicleNewSplineMoveTarget CreateFromSetValue(IVehicleNewSplineMoveTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleNewSplineMoveTarget
		{
			PocoInterface = value
		};
	}

	public new IVehicleNewSplineMoveTarget_SetValue ToSetValue()
	{
		return new IVehicleNewSplineMoveTarget_SetValue
		{
			Type = Type,
			TargetVehicle = TargetVehicle,
			IsLookDir = IsLookDir
		};
	}
}
