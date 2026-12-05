using AkiClient.Game.Aki.Character.BaseCharacter.Camera;

public class DefaultCameraGravity : BaseCameraGravity
{
	protected override void SetCameraGravityMode()
	{
		InternalSetCameraGravityMode(ECameraGravityMode.None);
	}

	public override Vector GravityEndLerpVector()
	{
		EndLerpGravityVector.DeepCopy(Vector.DownVectorProxy);
		return EndLerpGravityVector;
	}
}
