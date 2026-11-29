using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExitVehicleSeatStandUp : IExitVehicleType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExitVehicleSeatStandUp Instance;

	public override EExitVehicleType Type => (EExitVehicleType)Instance.Type;

	public static IExitVehicleSeatStandUp Create(Aki.UniverseEditor.Interface.Fbs.Action.IExitVehicleSeatStandUp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExitVehicleSeatStandUp
		{
			Instance = instance.Value
		};
	}
}
