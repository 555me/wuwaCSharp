using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

[RegisterPhotoCameraComponent(EPhotoCameraComponent.Display)]
public class PhotoCameraDisplayComponent : PhotoCameraComponentBase
{
	protected override void OnTick(float deltaTime)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (Host.CurrentConfig != null)
		{
			ACameraActor cameraActor = Host.CameraActor;
			if (cameraActor != null && ((UnrealObject)cameraActor).IsValid())
			{
				VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
				((AActor)cameraActor).D_K2_SetActorLocationAndRotation(virtualCamera.WorldLocation.ToUeVector(true), virtualCamera.WorldRotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, true);
				cameraActor.CameraComponent.SetFieldOfView(virtualCamera.Fov);
			}
		}
	}
}
