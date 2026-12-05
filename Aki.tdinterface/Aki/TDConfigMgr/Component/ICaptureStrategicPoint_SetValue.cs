namespace Aki.TDConfigMgr.Component;

public class ICaptureStrategicPoint_SetValue
{
	public EProgressBarControlType Type;

	public int MaxValue;

	public int InitValue;

	public int? ProgressPerformanceAttribute;

	public int IncreaseSpeed;

	public int DecreaseSpeed;

	public int? UnoccupiedDecreaseSpeed;

	public IStaticEntitiyMatch EnemyEntitiyMatch;

	public ECaptureStateType? CaptureType;
}
