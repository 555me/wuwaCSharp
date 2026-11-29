namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICaptureStrategicPointT
{
	public EProgressBarControlType Type { get; set; }

	public int MaxValue { get; set; }

	public int InitValue { get; set; }

	public int ProgressPerformanceAttribute { get; set; }

	public int IncreaseSpeed { get; set; }

	public int DecreaseSpeed { get; set; }

	public int UnoccupiedDecreaseSpeed { get; set; }

	public IStaticEntitiyMatchT EnemyEntitiyMatch { get; set; }

	public ECaptureStateType CaptureType { get; set; }

	public byte NullMask { get; set; }

	public ICaptureStrategicPointT()
	{
		Type = EProgressBarControlType.CaptureStrategicPoint;
		MaxValue = 0;
		InitValue = 0;
		ProgressPerformanceAttribute = 0;
		IncreaseSpeed = 0;
		DecreaseSpeed = 0;
		UnoccupiedDecreaseSpeed = 0;
		EnemyEntitiyMatch = null;
		CaptureType = ECaptureStateType.Default;
		NullMask = 0;
	}
}
