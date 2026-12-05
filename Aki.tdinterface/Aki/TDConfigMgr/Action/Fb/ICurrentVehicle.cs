using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICurrentVehicle : ITargetVehicle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICurrentVehicle Instance;

	public override ETargetVehicle Type => (ETargetVehicle)Instance.Type;

	public static ICurrentVehicle Create(Aki.UniverseEditor.Interface.Fbs.Action.ICurrentVehicle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICurrentVehicle
		{
			Instance = instance.Value
		};
	}
}
