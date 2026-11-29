namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAdjustFixedCameraRotateConfigT
{
	public float YawLimitMin { get; set; }

	public float YawLimitMax { get; set; }

	public float PitchLimitMin { get; set; }

	public float PitchLimitMax { get; set; }

	public float YawRotateSpeed { get; set; }

	public float PitchRotateSpeed { get; set; }

	public IAdjustFixedCameraRotateConfigT()
	{
		YawLimitMin = 0f;
		YawLimitMax = 0f;
		PitchLimitMin = 0f;
		PitchLimitMax = 0f;
		YawRotateSpeed = 0f;
		PitchRotateSpeed = 0f;
	}
}
