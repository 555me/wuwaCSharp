using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehiclePlayerMotor : ITargetVehicle
{
	protected new Aki.TDConfigMgr.Action.Fb.IVehiclePlayerMotor? FbInstance;

	protected new IVehiclePlayerMotor_SetValue? PocoInterface;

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

	public virtual int? SummonPositionEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SummonPositionEntityId;
			}
			return PocoInterface?.SummonPositionEntityId;
		}
		set
		{
			GetOrCreatePoco().SummonPositionEntityId = value;
		}
	}

	private IVehiclePlayerMotor_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehiclePlayerMotor 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehiclePlayerMotor_SetValue());
	}

	public static IVehiclePlayerMotor Create(Aki.TDConfigMgr.Action.Fb.IVehiclePlayerMotor? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehiclePlayerMotor
		{
			FbInstance = instance
		};
	}

	public static IVehiclePlayerMotor CreateFromSetValue(IVehiclePlayerMotor_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehiclePlayerMotor
		{
			PocoInterface = value
		};
	}

	public new IVehiclePlayerMotor_SetValue ToSetValue()
	{
		return new IVehiclePlayerMotor_SetValue
		{
			Type = Type,
			SummonPositionEntityId = SummonPositionEntityId
		};
	}
}
