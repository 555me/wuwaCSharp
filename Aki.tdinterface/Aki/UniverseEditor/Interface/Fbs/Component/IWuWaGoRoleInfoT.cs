using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoRoleInfoT
{
	public EWuWaGoRoleType RoleType { get; set; }

	public IVectorInfoT Position { get; set; }

	public IVectorInfoT Rotation { get; set; }

	public IWuWaGoRoleInfoT()
	{
		RoleType = EWuWaGoRoleType.AircraftSoldiers;
		Position = null;
		Rotation = null;
	}
}
