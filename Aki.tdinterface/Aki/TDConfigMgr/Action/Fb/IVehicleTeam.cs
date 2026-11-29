using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehicleTeam : ITargetVehicle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehicleTeam Instance;

	public override ETargetVehicle Type => (ETargetVehicle)Instance.Type;

	public virtual int TeamId => Instance.TeamId;

	public static IVehicleTeam Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehicleTeam? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleTeam
		{
			Instance = instance.Value
		};
	}
}
