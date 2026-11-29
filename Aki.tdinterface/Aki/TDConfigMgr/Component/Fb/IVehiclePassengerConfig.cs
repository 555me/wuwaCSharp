using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IVehiclePassengerConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IVehiclePassengerConfig Instance;

	public virtual int PassengerNpc => Instance.PassengerNpc;

	public virtual int Seat => Instance.Seat;

	public static IVehiclePassengerConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IVehiclePassengerConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehiclePassengerConfig
		{
			Instance = instance.Value
		};
	}
}
