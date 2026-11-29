namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class DollGrabCameraConfig
{
	public Vector CameraLocation = Vector.Create();

	public Rotator CameraRotation = Rotator.Create();

	public float FadeInTime;

	public float FadeOutTime;

	public bool IsDisableCollision;

	public bool IsDisableDither;

	public float Fov;

	public DollGrabCameraConfig(Vector cameraLocation, Rotator cameraRotation, float fadeInTime, float fadeOutTime, bool isDisableCollision, bool isDisableDither, float fov)
	{
		CameraLocation.DeepCopy(cameraLocation);
		CameraRotation.DeepCopy(cameraRotation);
		FadeInTime = fadeInTime;
		FadeOutTime = fadeOutTime;
		IsDisableCollision = isDisableCollision;
		IsDisableDither = isDisableDither;
		Fov = fov;
	}
}
