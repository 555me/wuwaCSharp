using AkiClient.Game.Aki.Character.BaseCharacter.Camera;

public class BaseCameraGravity
{
	public CameraGravityController? Owner;

	public CameraGravityDirectionConfig? CameraGravityConfig;

	protected readonly Vector StartLerpGravityVector = Vector.Create();

	protected readonly Vector EndLerpGravityVector = Vector.Create();

	public void Init(CameraGravityController owner, CameraGravityDirectionConfig config)
	{
		Owner = owner;
		CameraGravityConfig = config;
		StartLerpGravityVector.DeepCopy(Owner.GetCurrentCameraGravityDirect());
		SetCameraGravityMode();
	}

	protected void InternalSetCameraGravityMode(ECameraGravityMode cameraGravityMode)
	{
		Owner.SetCurrentCameraGravityMode(cameraGravityMode);
	}

	protected virtual void SetCameraGravityMode()
	{
	}

	public Vector GravityStartLerpVector()
	{
		return StartLerpGravityVector;
	}

	public virtual Vector GravityEndLerpVector()
	{
		return EndLerpGravityVector;
	}
}
