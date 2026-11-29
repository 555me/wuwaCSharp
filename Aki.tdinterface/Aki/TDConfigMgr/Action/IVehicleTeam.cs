using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehicleTeam : ITargetVehicle
{
	protected new Aki.TDConfigMgr.Action.Fb.IVehicleTeam? FbInstance;

	protected new IVehicleTeam_SetValue? PocoInterface;

	public override ETargetVehicle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetVehicle.Current;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TeamId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TeamId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TeamId;
		}
		set
		{
			GetOrCreatePoco().TeamId = value;
		}
	}

	private IVehicleTeam_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleTeam 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleTeam_SetValue());
	}

	public static IVehicleTeam Create(Aki.TDConfigMgr.Action.Fb.IVehicleTeam? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleTeam
		{
			FbInstance = instance
		};
	}

	public static IVehicleTeam CreateFromSetValue(IVehicleTeam_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleTeam
		{
			PocoInterface = value
		};
	}

	public new IVehicleTeam_SetValue ToSetValue()
	{
		return new IVehicleTeam_SetValue
		{
			Type = Type,
			TeamId = TeamId
		};
	}
}
