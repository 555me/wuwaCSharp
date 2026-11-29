using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITriggeredVehicle : ITargetVehicle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITriggeredVehicle Instance;

	public override ETargetVehicle Type => (ETargetVehicle)Instance.Type;

	public static ITriggeredVehicle Create(Aki.UniverseEditor.Interface.Fbs.Action.ITriggeredVehicle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITriggeredVehicle
		{
			Instance = instance.Value
		};
	}
}
