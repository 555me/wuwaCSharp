using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IVehicleRoleRideAnimConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IVehicleRoleRideAnimConfig? FbInstance;

	protected IVehicleRoleRideAnimConfig_SetValue? PocoInterface;

	public virtual int RoleId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RoleId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.RoleId;
		}
		set
		{
			GetOrCreatePoco().RoleId = value;
		}
	}

	public virtual string RideAnim
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RideAnim;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.RideAnim;
		}
		set
		{
			GetOrCreatePoco().RideAnim = value;
		}
	}

	private IVehicleRoleRideAnimConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleRoleRideAnimConfig_SetValue());
	}

	public static IVehicleRoleRideAnimConfig Create(Aki.TDConfigMgr.Component.Fb.IVehicleRoleRideAnimConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleRoleRideAnimConfig
		{
			FbInstance = instance
		};
	}

	public static IVehicleRoleRideAnimConfig CreateFromSetValue(IVehicleRoleRideAnimConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleRoleRideAnimConfig
		{
			PocoInterface = value
		};
	}

	public IVehicleRoleRideAnimConfig_SetValue ToSetValue()
	{
		return new IVehicleRoleRideAnimConfig_SetValue
		{
			RoleId = RoleId,
			RideAnim = RideAnim
		};
	}
}
