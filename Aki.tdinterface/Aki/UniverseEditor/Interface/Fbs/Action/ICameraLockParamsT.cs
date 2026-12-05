namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraLockParamsT
{
	public float RelativeYawHardMin { get; set; }

	public float RelativeYawHardMax { get; set; }

	public float RelativePitchHardMin { get; set; }

	public float RelativePitchHardMax { get; set; }

	public float YawSignAdaptionLockDirection { get; set; }

	public float RelativeRotationLagYawSpeedMin { get; set; }

	public float RelativeRotationLagYawSpeedMax { get; set; }

	public float RelativeRotationLagYawAngleRange { get; set; }

	public float RelativeRotationLagPitchSpeedMin { get; set; }

	public float RelativeRotationLagPitchSpeedMax { get; set; }

	public float RelativeRotationLagPitchAngleRange { get; set; }

	public float RelativeRotationLagRatioMin { get; set; }

	public float RelativeRotationLagRatioMax { get; set; }

	public float RelativeRotationLagDistanceRangeMin { get; set; }

	public float RelativeRotationLagDistanceRangeMax { get; set; }

	public ICameraLockParamsT()
	{
		RelativeYawHardMin = 0f;
		RelativeYawHardMax = 0f;
		RelativePitchHardMin = 0f;
		RelativePitchHardMax = 0f;
		YawSignAdaptionLockDirection = 0f;
		RelativeRotationLagYawSpeedMin = 0f;
		RelativeRotationLagYawSpeedMax = 0f;
		RelativeRotationLagYawAngleRange = 0f;
		RelativeRotationLagPitchSpeedMin = 0f;
		RelativeRotationLagPitchSpeedMax = 0f;
		RelativeRotationLagPitchAngleRange = 0f;
		RelativeRotationLagRatioMin = 0f;
		RelativeRotationLagRatioMax = 0f;
		RelativeRotationLagDistanceRangeMin = 0f;
		RelativeRotationLagDistanceRangeMax = 0f;
	}
}
