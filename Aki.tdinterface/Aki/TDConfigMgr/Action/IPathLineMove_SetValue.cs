namespace Aki.TDConfigMgr.Action;

public class IPathLineMove_SetValue
{
	public ESplineMovePattern Type;

	public float? MaxOffsetDistance;

	public bool? IsOneWay;

	public float? LayerVerticalLimit;

	public bool? DynamicGravity;

	public float? GravitySwitchAngularVelocity;

	public int? AutoExitDistance;

	public IPathLineFacingType? FacingConfig;

	public string? SplineMoveConfigDaPath;

	public bool? IsAdaptiveClimbInput;

	public bool? IsDisableStopAnim;

	public bool? IsAllowEarlyExitClimb;
}
