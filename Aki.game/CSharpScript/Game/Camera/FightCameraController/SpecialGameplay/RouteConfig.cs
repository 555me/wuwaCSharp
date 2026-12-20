using AkiClient.Game.Aki.Data.Camera.DynamicCamera;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class RouteConfig
{
	public BP_DynamicCameraFollowConfig_C? FollowConfig { get; init; }

	public BP_DynamicCameraConfig_C? CameraConfig { get; init; }

	public BP_DynamicCameraShot_C? CameraShot { get; init; }
}
