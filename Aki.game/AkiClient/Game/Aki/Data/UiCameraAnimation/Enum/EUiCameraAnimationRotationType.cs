using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/UiCameraAnimation/Enum/EUiCameraAnimationRotationType.EUiCameraAnimationRotationType")]
public enum EUiCameraAnimationRotationType : byte
{
	WorldRotation,
	CurrentCameraRotation,
	TargetRotation,
	TargetForwardRotation,
	EUiCameraAnimationRotationType_MAX
}
