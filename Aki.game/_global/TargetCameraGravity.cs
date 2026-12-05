using AkiClient.Game.Aki.Character.BaseCharacter.Camera;

public class TargetCameraGravity : BaseCameraGravity
{
	protected override void SetCameraGravityMode()
	{
		InternalSetCameraGravityMode(ECameraGravityMode.CameraTargetGravityDirect);
	}

	public override Vector GravityEndLerpVector()
	{
		EndLerpGravityVector.DeepCopy(Owner.GetGravityDirectForActor());
		return EndLerpGravityVector;
	}
}
