using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFishingBoatVehicle : ITargetVehicle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFishingBoatVehicle Instance;

	public override ETargetVehicle Type => (ETargetVehicle)Instance.Type;

	public static IFishingBoatVehicle Create(Aki.UniverseEditor.Interface.Fbs.Action.IFishingBoatVehicle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFishingBoatVehicle
		{
			Instance = instance.Value
		};
	}
}
