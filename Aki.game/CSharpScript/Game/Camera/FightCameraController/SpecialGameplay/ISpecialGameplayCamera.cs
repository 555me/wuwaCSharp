using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public interface ISpecialGameplayCamera
{
	void OnInit(ACameraActor camera, CameraModelInstance cameraModel);

	void Update(float deltaTime);

	void OnDestroy();
}
