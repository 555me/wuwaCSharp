using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExitVehicleStandUp : IExitVehicleType
{
	protected new Aki.TDConfigMgr.Action.Fb.IExitVehicleStandUp? FbInstance;

	protected new IExitVehicleStandUp_SetValue? PocoInterface;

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

	private IExitVehicleStandUp_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExitVehicleStandUp 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExitVehicleStandUp_SetValue());
	}

	public static IExitVehicleStandUp Create(Aki.TDConfigMgr.Action.Fb.IExitVehicleStandUp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExitVehicleStandUp
		{
			FbInstance = instance
		};
	}

	public static IExitVehicleStandUp CreateFromSetValue(IExitVehicleStandUp_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExitVehicleStandUp
		{
			PocoInterface = value
		};
	}

	public new IExitVehicleStandUp_SetValue ToSetValue()
	{
		return new IExitVehicleStandUp_SetValue
		{
			Type = Type
		};
	}
}
