using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IVehicleGenerateByVehicleTeamTemplate : IVehicleGenerationType
{
	protected new Aki.TDConfigMgr.Component.Fb.IVehicleGenerateByVehicleTeamTemplate? FbInstance;

	protected new IVehicleGenerateByVehicleTeamTemplate_SetValue? PocoInterface;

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

	private IVehicleGenerateByVehicleTeamTemplate_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleGenerateByVehicleTeamTemplate 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleGenerateByVehicleTeamTemplate_SetValue());
	}

	public static IVehicleGenerateByVehicleTeamTemplate Create(Aki.TDConfigMgr.Component.Fb.IVehicleGenerateByVehicleTeamTemplate? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleGenerateByVehicleTeamTemplate
		{
			FbInstance = instance
		};
	}

	public static IVehicleGenerateByVehicleTeamTemplate CreateFromSetValue(IVehicleGenerateByVehicleTeamTemplate_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleGenerateByVehicleTeamTemplate
		{
			PocoInterface = value
		};
	}

	public new IVehicleGenerateByVehicleTeamTemplate_SetValue ToSetValue()
	{
		return new IVehicleGenerateByVehicleTeamTemplate_SetValue
		{
			Type = Type,
			Id = Id,
			Weight = Weight
		};
	}
}
