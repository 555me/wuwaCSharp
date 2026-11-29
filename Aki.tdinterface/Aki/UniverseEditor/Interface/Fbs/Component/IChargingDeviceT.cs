namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IChargingDeviceT
{
	public EProgressBarControlType Type { get; set; }

	public int MaxValue { get; set; }

	public int InitValue { get; set; }

	public int ProgressPerformanceAttribute { get; set; }

	public int IncreaseSpeed { get; set; }

	public int HitExtraValue { get; set; }

	public byte NullMask { get; set; }

	public IChargingDeviceT()
	{
		Type = EProgressBarControlType.CaptureStrategicPoint;
		MaxValue = 0;
		InitValue = 0;
		ProgressPerformanceAttribute = 0;
		IncreaseSpeed = 0;
		HitExtraValue = 0;
		NullMask = 0;
	}
}
