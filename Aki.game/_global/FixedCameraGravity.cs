using AkiClient.Game.Aki.Character.BaseCharacter.Camera;

public class FixedCameraGravity : BaseCameraGravity
{
	protected override void SetCameraGravityMode()
	{
		InternalSetCameraGravityMode(ECameraGravityMode.FixedGravityDirect);
	}

	public override Vector GravityEndLerpVector()
	{
		EndLerpGravityVector.DeepCopy(CameraGravityConfig.TargetGravity);
		return EndLerpGravityVector;
	}
}
