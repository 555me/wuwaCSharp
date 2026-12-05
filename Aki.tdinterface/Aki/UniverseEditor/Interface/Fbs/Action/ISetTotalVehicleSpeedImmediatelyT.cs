using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetTotalVehicleSpeedImmediatelyT
{
	public ESetVehicleSpeedImmediatelyType Type { get; set; }

	public TProcessedValueUnion Speed { get; set; }

	public ISetTotalVehicleSpeedImmediatelyT()
	{
		Type = ESetVehicleSpeedImmediatelyType.TotalSpeed;
		Speed = null;
	}
}
