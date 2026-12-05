using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetHorizontalVerticalSpeedImmediatelyT
{
	public ESetVehicleSpeedImmediatelyType Type { get; set; }

	public TProcessedValueUnion HorizontalSpeed { get; set; }

	public TProcessedValueUnion VerticalSpeed { get; set; }

	public ISetHorizontalVerticalSpeedImmediatelyT()
	{
		Type = ESetVehicleSpeedImmediatelyType.TotalSpeed;
		HorizontalSpeed = null;
		VerticalSpeed = null;
	}
}
