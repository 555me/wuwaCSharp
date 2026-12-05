namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IProgressBarControlT
{
	public EProgressBarControlType Type { get; set; }

	public int MaxValue { get; set; }

	public int InitValue { get; set; }

	public int ProgressPerformanceAttribute { get; set; }

	public byte NullMask { get; set; }

	public IProgressBarControlT()
	{
		Type = EProgressBarControlType.CaptureStrategicPoint;
		MaxValue = 0;
		InitValue = 0;
		ProgressPerformanceAttribute = 0;
		NullMask = 0;
	}
}
