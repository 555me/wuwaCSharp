namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICaptureStrategicPoint2T
{
	public EProgressBarControlType Type { get; set; }

	public int MaxValue { get; set; }

	public int InitValue { get; set; }

	public int ProgressPerformanceAttribute { get; set; }

	public IStaticEntitiyMatchT EnemyEntitiyMatch { get; set; }

	public float PlayerInMonsterOutCaptureSpeed { get; set; }

	public float PlayerInMonsterInCaptureSpeed { get; set; }

	public float PlayerOutMonsterOutCaptureSpeed { get; set; }

	public float PlayerOutMonsterInCaptureSpeed { get; set; }

	public byte NullMask { get; set; }

	public ICaptureStrategicPoint2T()
	{
		Type = EProgressBarControlType.CaptureStrategicPoint;
		MaxValue = 0;
		InitValue = 0;
		ProgressPerformanceAttribute = 0;
		EnemyEntitiyMatch = null;
		PlayerInMonsterOutCaptureSpeed = 0f;
		PlayerInMonsterInCaptureSpeed = 0f;
		PlayerOutMonsterOutCaptureSpeed = 0f;
		PlayerOutMonsterInCaptureSpeed = 0f;
		NullMask = 0;
	}
}
