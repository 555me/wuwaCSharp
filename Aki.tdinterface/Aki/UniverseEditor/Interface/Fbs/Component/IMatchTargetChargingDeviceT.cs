using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMatchTargetChargingDeviceT
{
	public EProgressBarControlType Type { get; set; }

	public int MaxValue { get; set; }

	public int InitValue { get; set; }

	public int ProgressPerformanceAttribute { get; set; }

	public IEntityMatchT Match { get; set; }

	public int IncreaseSpeed { get; set; }

	public int DecreaseSpeed { get; set; }

	public bool RayCastCheck { get; set; }

	public IVectorInfoT RayCastCenter { get; set; }

	public byte NullMask { get; set; }

	public IMatchTargetChargingDeviceT()
	{
		Type = EProgressBarControlType.CaptureStrategicPoint;
		MaxValue = 0;
		InitValue = 0;
		ProgressPerformanceAttribute = 0;
		Match = null;
		IncreaseSpeed = 0;
		DecreaseSpeed = 0;
		RayCastCheck = false;
		RayCastCenter = null;
		NullMask = 0;
	}
}
