using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITargetVehicle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITargetVehicle Instance;

	public virtual ETargetVehicle Type => (ETargetVehicle)Instance.Type;

	public static ITargetVehicle Create(Aki.UniverseEditor.Interface.Fbs.Action.ITargetVehicle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITargetVehicle
		{
			Instance = instance.Value
		};
	}
}
