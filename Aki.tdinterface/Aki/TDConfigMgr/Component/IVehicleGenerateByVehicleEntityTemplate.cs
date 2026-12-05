using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IVehicleGenerateByVehicleEntityTemplate : IVehicleGenerationType
{
	protected new Aki.TDConfigMgr.Component.Fb.IVehicleGenerateByVehicleEntityTemplate? FbInstance;

	protected new IVehicleGenerateByVehicleEntityTemplate_SetValue? PocoInterface;

	public override EVehicleGenerationType Type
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

	public override int Id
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

	public override int Weight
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

	private IVehicleGenerateByVehicleEntityTemplate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleGenerateByVehicleEntityTemplate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleGenerateByVehicleEntityTemplate_SetValue());
	}

	public static IVehicleGenerateByVehicleEntityTemplate Create(Aki.TDConfigMgr.Component.Fb.IVehicleGenerateByVehicleEntityTemplate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleGenerateByVehicleEntityTemplate
		{
			FbInstance = instance
		};
	}

	public static IVehicleGenerateByVehicleEntityTemplate CreateFromSetValue(IVehicleGenerateByVehicleEntityTemplate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleGenerateByVehicleEntityTemplate
		{
			PocoInterface = value
		};
	}

	public new IVehicleGenerateByVehicleEntityTemplate_SetValue ToSetValue()
	{
		return new IVehicleGenerateByVehicleEntityTemplate_SetValue
		{
			Type = Type,
			Id = Id,
			Weight = Weight
		};
	}
}
