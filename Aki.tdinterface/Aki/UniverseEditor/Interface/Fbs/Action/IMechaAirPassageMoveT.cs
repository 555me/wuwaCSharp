namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMechaAirPassageMoveT
{
	public ESplineMovePattern Type { get; set; }

	public float MaxOffsetDistance { get; set; }

	public bool IsOneWay { get; set; }

	public float LayerVerticalLimit { get; set; }

	public bool DynamicGravity { get; set; }

	public float GravitySwitchAngularVelocity { get; set; }

	public int AutoExitDistance { get; set; }

	public float ForwardAngleLimit { get; set; }

	public string ForwardAngleLimitCurve { get; set; }

	public string InputCorrectionCurve { get; set; }

	public float InputCorrectionBaseAngle { get; set; }

	public float CorrectionPredictionDistance { get; set; }

	public byte NullMask { get; set; }

	public IMechaAirPassageMoveT()
	{
		Type = ESplineMovePattern.PathLine;
		MaxOffsetDistance = 0f;
		IsOneWay = false;
		LayerVerticalLimit = 0f;
		DynamicGravity = false;
		GravitySwitchAngularVelocity = 0f;
		AutoExitDistance = 0;
		ForwardAngleLimit = 0f;
		ForwardAngleLimitCurve = null;
		InputCorrectionCurve = null;
		InputCorrectionBaseAngle = 0f;
		CorrectionPredictionDistance = 0f;
		NullMask = 0;
	}
}
