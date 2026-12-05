using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehicleEnteringNpcTarget : IVehicleEnteringTarget
{
	protected new Aki.TDConfigMgr.Action.Fb.IVehicleEnteringNpcTarget? FbInstance;

	protected new IVehicleEnteringNpcTarget_SetValue? PocoInterface;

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

	private IVehicleEnteringNpcTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleEnteringNpcTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleEnteringNpcTarget_SetValue());
	}

	public static IVehicleEnteringNpcTarget Create(Aki.TDConfigMgr.Action.Fb.IVehicleEnteringNpcTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleEnteringNpcTarget
		{
			FbInstance = instance
		};
	}

	public static IVehicleEnteringNpcTarget CreateFromSetValue(IVehicleEnteringNpcTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleEnteringNpcTarget
		{
			PocoInterface = value
		};
	}

	public new IVehicleEnteringNpcTarget_SetValue ToSetValue()
	{
		return new IVehicleEnteringNpcTarget_SetValue
		{
			Type = Type,
			TargetVehicle = TargetVehicle,
			TargetNpc = TargetNpc
		};
	}
}
