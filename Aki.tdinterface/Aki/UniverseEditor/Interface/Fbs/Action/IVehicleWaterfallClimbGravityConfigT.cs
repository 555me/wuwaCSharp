using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehicleWaterfallClimbGravityConfigT
{
	public int SafePositionEntityId { get; set; }

	public EWorldAxisType GravityDirection { get; set; }

	public IVehicleWaterfallClimbGravityConfigT()
	{
		SafePositionEntityId = 0;
		GravityDirection = EWorldAxisType.PositiveX;
	}
}
