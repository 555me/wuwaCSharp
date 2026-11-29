namespace Aki.TDConfigMgr.Action;

public class IMotorcycleTrack_SetValue
{
	public ESplineMovePattern Type;

	public float? MaxOffsetDistance;

	public bool? IsOneWay;

	public float? LayerVerticalLimit;

	public bool? DynamicGravity;

	public float? GravitySwitchAngularVelocity;

	public int? AutoExitDistance;

	public bool? DisableAutoForward;

	public float? LongitudinalAngleLimit;

	public float ForwardAngleLimit;

	public string? ForwardAngleLimitCurve;

	public string InputCorrectionCurve;

	public float? InputCorrectionBaseAngle;

	public float? CorrectionPredictionDistance;

	public string AccelerationCorrectionCurve;

	public IAutomaticDrive? AutomaticDrive;
}
