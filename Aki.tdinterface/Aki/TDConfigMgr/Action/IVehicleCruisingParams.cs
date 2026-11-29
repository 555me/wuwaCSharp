using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehicleCruisingParams
{
	protected Aki.TDConfigMgr.Action.Fb.IVehicleCruisingParams? FbInstance;

	protected IVehicleCruisingParams_SetValue? PocoInterface;

	public virtual float ForwardSpeed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForwardSpeed;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ForwardSpeed;
		}
		set
		{
			GetOrCreatePoco().ForwardSpeed = value;
		}
	}

	public virtual float ForwardAcceleration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ForwardAcceleration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ForwardAcceleration;
		}
		set
		{
			GetOrCreatePoco().ForwardAcceleration = value;
		}
	}

	public virtual bool? DisableSprint
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableSprint;
			}
			return PocoInterface?.DisableSprint;
		}
		set
		{
			GetOrCreatePoco().DisableSprint = value;
		}
	}

	private IVehicleCruisingParams_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleCruisingParams 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleCruisingParams_SetValue());
	}

	public static IVehicleCruisingParams Create(Aki.TDConfigMgr.Action.Fb.IVehicleCruisingParams? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleCruisingParams
		{
			FbInstance = instance
		};
	}

	public static IVehicleCruisingParams CreateFromSetValue(IVehicleCruisingParams_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleCruisingParams
		{
			PocoInterface = value
		};
	}

	public IVehicleCruisingParams_SetValue ToSetValue()
	{
		return new IVehicleCruisingParams_SetValue
		{
			ForwardSpeed = ForwardSpeed,
			ForwardAcceleration = ForwardAcceleration,
			DisableSprint = DisableSprint
		};
	}
}
