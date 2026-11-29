namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorcycleTrackT
{
	public ESplineMovePattern Type { get; set; }

	public float MaxOffsetDistance { get; set; }

	public bool IsOneWay { get; set; }

	public float LayerVerticalLimit { get; set; }

	public bool DynamicGravity { get; set; }

	public float GravitySwitchAngularVelocity { get; set; }

	public int AutoExitDistance { get; set; }

	public bool DisableAutoForward { get; set; }

	public float LongitudinalAngleLimit { get; set; }

	public float ForwardAngleLimit { get; set; }

	public string ForwardAngleLimitCurve { get; set; }

	public string InputCorrectionCurve { get; set; }

	public float InputCorrectionBaseAngle { get; set; }

	public float CorrectionPredictionDistance { get; set; }

	public string AccelerationCorrectionCurve { get; set; }

	public IAutomaticDriveT AutomaticDrive { get; set; }

	public ushort NullMask { get; set; }

	public IMotorcycleTrackT()
	{
		Type = ESplineMovePattern.PathLine;
		MaxOffsetDistance = 0f;
		IsOneWay = false;
		LayerVerticalLimit = 0f;
		DynamicGravity = false;
		GravitySwitchAngularVelocity = 0f;
		AutoExitDistance = 0;
		DisableAutoForward = false;
		LongitudinalAngleLimit = 0f;
		ForwardAngleLimit = 0f;
		ForwardAngleLimitCurve = null;
		InputCorrectionCurve = null;
		InputCorrectionBaseAngle = 0f;
		CorrectionPredictionDistance = 0f;
		AccelerationCorrectionCurve = null;
		AutomaticDrive = null;
		NullMask = 0;
	}
}
