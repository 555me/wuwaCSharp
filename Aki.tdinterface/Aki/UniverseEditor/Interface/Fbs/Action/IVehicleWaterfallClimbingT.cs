namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleWaterfallClimbingT
{
	public int SplineEntityId { get; set; }

	public IVehicleWaterfallClimbGravityConfigT ChangeGravity { get; set; }

	public IVehicleWaterfallClimbingT()
	{
		SplineEntityId = 0;
		ChangeGravity = null;
	}
}
