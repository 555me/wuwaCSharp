using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IVehicleGenerationType
{
	protected Aki.TDConfigMgr.Component.Fb.IVehicleGenerationType? FbInstance;

	protected IVehicleGenerationType_SetValue? PocoInterface;

	public virtual EVehicleGenerationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVehicleGenerationType.VehicleEntityTemplate;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual int Weight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Weight;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Weight;
		}
		set
		{
			GetOrCreatePoco().Weight = value;
		}
	}

	private IVehicleGenerationType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleGenerationType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleGenerationType_SetValue());
	}

	public static IVehicleGenerationType Create(Aki.TDConfigMgr.Component.Fb.IVehicleGenerationType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleGenerationType
		{
			FbInstance = instance
		};
	}

	public static IVehicleGenerationType CreateFromSetValue(IVehicleGenerationType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleGenerationType
		{
			PocoInterface = value
		};
	}

	public IVehicleGenerationType_SetValue ToSetValue()
	{
		return new IVehicleGenerationType_SetValue
		{
			Type = Type,
			Id = Id,
			Weight = Weight
		};
	}
}
