using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExitVehicleType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExitVehicleType Instance;

	public virtual EExitVehicleType Type => (EExitVehicleType)Instance.Type;

	public static IExitVehicleType Create(Aki.UniverseEditor.Interface.Fbs.Action.IExitVehicleType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExitVehicleType
		{
			Instance = instance.Value
		};
	}
}
