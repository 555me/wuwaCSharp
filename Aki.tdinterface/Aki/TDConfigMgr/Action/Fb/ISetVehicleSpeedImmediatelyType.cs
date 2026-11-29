using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetVehicleSpeedImmediatelyType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetVehicleSpeedImmediatelyType Instance;

	public virtual ESetVehicleSpeedImmediatelyType Type => (ESetVehicleSpeedImmediatelyType)Instance.Type;

	public static ISetVehicleSpeedImmediatelyType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetVehicleSpeedImmediatelyType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetVehicleSpeedImmediatelyType
		{
			Instance = instance.Value
		};
	}
}
