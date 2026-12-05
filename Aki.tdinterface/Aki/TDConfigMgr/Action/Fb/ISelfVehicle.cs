using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISelfVehicle : ITargetVehicle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISelfVehicle Instance;

	public override ETargetVehicle Type => (ETargetVehicle)Instance.Type;

	public static ISelfVehicle Create(Aki.UniverseEditor.Interface.Fbs.Action.ISelfVehicle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISelfVehicle
		{
			Instance = instance.Value
		};
	}
}
