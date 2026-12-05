namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimedStrikeDeviceT
{
	public EProgressBarControlType Type { get; set; }

	public int MaxValue { get; set; }

	public int InitValue { get; set; }

	public int ProgressPerformanceAttribute { get; set; }

	public int AddValue { get; set; }

	public int Timeout { get; set; }

	public int FallbackValue { get; set; }

	public int FallbackInterval { get; set; }

	public int ZeroValuePerformanceAttribute { get; set; }

	public int AscendPerformanceAttribute { get; set; }

	public int DescendPerformanceAttribute { get; set; }

	public byte NullMask { get; set; }

	public ITimedStrikeDeviceT()
	{
		Type = EProgressBarControlType.CaptureStrategicPoint;
		MaxValue = 0;
		InitValue = 0;
		ProgressPerformanceAttribute = 0;
		AddValue = 0;
		Timeout = 0;
		FallbackValue = 0;
		FallbackInterval = 0;
		ZeroValuePerformanceAttribute = 0;
		AscendPerformanceAttribute = 0;
		DescendPerformanceAttribute = 0;
		NullMask = 0;
	}
}
