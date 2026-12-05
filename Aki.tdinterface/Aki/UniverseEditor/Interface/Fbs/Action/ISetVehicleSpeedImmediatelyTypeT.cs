namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetVehicleSpeedImmediatelyTypeT
{
	public ESetVehicleSpeedImmediatelyType Type { get; set; }

	public ISetVehicleSpeedImmediatelyTypeT()
	{
		Type = ESetVehicleSpeedImmediatelyType.TotalSpeed;
	}
}
