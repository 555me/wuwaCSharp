namespace Aki.TDConfigMgr.Action;

public class IMechaAirPassageMove_SetValue
{
	public ESplineMovePattern Type;

	public float? MaxOffsetDistance;

	public bool? IsOneWay;

	public float? LayerVerticalLimit;

	public bool? DynamicGravity;

	public float? GravitySwitchAngularVelocity;

	public int? AutoExitDistance;

	public float ForwardAngleLimit;

	public string? ForwardAngleLimitCurve;

	public string InputCorrectionCurve;

	public float? InputCorrectionBaseAngle;

	public float? CorrectionPredictionDistance;
}
