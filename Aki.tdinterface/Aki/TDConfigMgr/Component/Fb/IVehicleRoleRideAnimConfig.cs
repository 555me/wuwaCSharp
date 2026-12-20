using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IVehicleRoleRideAnimConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IVehicleRoleRideAnimConfig Instance;

	public virtual int RoleId => Instance.RoleId;

	public virtual string RideAnim => Instance.RideAnim;

	public static IVehicleRoleRideAnimConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IVehicleRoleRideAnimConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleRoleRideAnimConfig
		{
			Instance = instance.Value
		};
	}
}
