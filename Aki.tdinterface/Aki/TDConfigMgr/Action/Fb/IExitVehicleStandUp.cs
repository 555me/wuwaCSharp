using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExitVehicleStandUp : IExitVehicleType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExitVehicleStandUp Instance;

	public override EExitVehicleType Type => (EExitVehicleType)Instance.Type;

	public static IExitVehicleStandUp Create(Aki.UniverseEditor.Interface.Fbs.Action.IExitVehicleStandUp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExitVehicleStandUp
		{
			Instance = instance.Value
		};
	}
}
