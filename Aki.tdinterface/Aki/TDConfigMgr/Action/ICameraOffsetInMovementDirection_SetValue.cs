namespace Aki.TDConfigMgr.Action;

public class ICameraOffsetInMovementDirection_SetValue
{
	public float MinInterpolationSpeed;

	public float MaxInterpolationSpeed;

	public float OffsetDistance1;

	public float OffsetDistance2;

	public IBaseCurve? OffsetCurve;

	public int? CenteringWaitTime;

	public int? StartupWaitTime;
}
