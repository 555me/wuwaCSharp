namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleEntityT
{
	public ETargetEntityType Type { get; set; }

	public TTargetVehicleUnion Vehicle { get; set; }

	public IVehicleEntityT()
	{
		Type = ETargetEntityType.Target;
		Vehicle = null;
	}
}
