using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IExitVehicleType
{
	protected Aki.TDConfigMgr.Action.Fb.IExitVehicleType? FbInstance;

	protected IExitVehicleType_SetValue? PocoInterface;

	public virtual EExitVehicleType Type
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

	private IExitVehicleType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IExitVehicleType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IExitVehicleType_SetValue());
	}

	public static IExitVehicleType Create(Aki.TDConfigMgr.Action.Fb.IExitVehicleType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IExitVehicleType
		{
			FbInstance = instance
		};
	}

	public static IExitVehicleType CreateFromSetValue(IExitVehicleType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IExitVehicleType
		{
			PocoInterface = value
		};
	}

	public IExitVehicleType_SetValue ToSetValue()
	{
		return new IExitVehicleType_SetValue
		{
			Type = Type
		};
	}
}
