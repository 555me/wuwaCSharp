using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/UiCameraAnimation/Enum/EUiCameraAnimationTargetType.EUiCameraAnimationTargetType")]
public enum EUiCameraAnimationTargetType : byte
{
	None,
	Player,
	Npc,
	UiSceneRole,
	UiSceneSkeletal,
	UiVisionHandBook,
	UiGlider,
	SailDock,
	UiSceneHulu,
	UiInfrastructure,
	UiSceneActor,
	UiSceneFormationRole,
	EUiCameraAnimationTargetType_MAX
}
