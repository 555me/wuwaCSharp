using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExitVehicleLaunch : IExitVehicleType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExitVehicleLaunch Instance;

	public override EExitVehicleType Type => (EExitVehicleType)Instance.Type;

	public static IExitVehicleLaunch Create(Aki.UniverseEditor.Interface.Fbs.Action.IExitVehicleLaunch? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExitVehicleLaunch
		{
			Instance = instance.Value
		};
	}
}
