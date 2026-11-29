public class CameraFadeOutData
{
	public bool ModifyArmLength;

	public float StartArmLength;

	public float ArmLength;

	public bool ModifyArmOffset;

	public Vector StartArmOffset = Vector.Create();

	public Vector ArmOffset = Vector.Create();

	public bool ModifyCameraOffset;

	public Vector StartCameraOffset = Vector.Create();

	public Vector CameraOffset = Vector.Create();

	public bool ModifyZoomModifier;

	public float StartFinalArmLength;

	public float FinalArmLength;

	public bool ModifyFov;

	public float StartFov;

	public float Fov;

	public bool ModifyArmRotationPitch;

	public bool ModifyArmRotationYaw;

	public bool ModifyArmRotationRoll;

	public float StartArmRotationPitch;

	public float StartArmRotationYaw;

	public float StartArmRotationRoll;

	public float ArmRotationPitch;

	public float ArmRotationYaw;

	public float ArmRotationRoll;

	public bool ModifyPlayerLocation;

	public Vector StartPlayerLocation = Vector.Create();

	public Vector PlayerLocation = Vector.Create();

	public float ElapsedTime;

	public float FadeOutTotalTime;

	public bool UseFadeOutTimeLerp;

	public CurveBase? BlendOutCurve;
}
