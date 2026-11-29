namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleControlTypeT
{
	public EVehicleControlType Type { get; set; }

	public IVehicleControlTypeT()
	{
		Type = EVehicleControlType.EnterPathMoving;
	}
}
