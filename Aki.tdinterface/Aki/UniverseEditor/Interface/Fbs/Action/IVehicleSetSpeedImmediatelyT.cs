namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleSetSpeedImmediatelyT
{
	public TVehicleSetSpeedImmediatelyUnion SetSpeedConfig { get; set; }

	public IVehicleSetSpeedImmediatelyT()
	{
		SetSpeedConfig = null;
	}
}
