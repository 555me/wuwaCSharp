using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehicleEntity : ITargetEntityType
{
	protected new Aki.TDConfigMgr.Action.Fb.IVehicleEntity? FbInstance;

	protected new IVehicleEntity_SetValue? PocoInterface;

	public override ETargetEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetEntityType.Target;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ITargetVehicle Vehicle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Vehicle;
			}
			return PocoInterface?.Vehicle;
		}
		set
		{
			GetOrCreatePoco().Vehicle = value;
		}
	}

	private IVehicleEntity_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleEntity 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleEntity_SetValue());
	}

	public static IVehicleEntity Create(Aki.TDConfigMgr.Action.Fb.IVehicleEntity? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleEntity
		{
			FbInstance = instance
		};
	}

	public static IVehicleEntity CreateFromSetValue(IVehicleEntity_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleEntity
		{
			PocoInterface = value
		};
	}

	public new IVehicleEntity_SetValue ToSetValue()
	{
		return new IVehicleEntity_SetValue
		{
			Type = Type,
			Vehicle = Vehicle
		};
	}
}
