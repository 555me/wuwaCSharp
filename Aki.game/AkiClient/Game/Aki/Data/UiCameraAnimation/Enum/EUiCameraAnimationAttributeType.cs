using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.UiCameraAnimation.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/UiCameraAnimation/Enum/EUiCameraAnimationAttributeType.EUiCameraAnimationAttributeType")]
public enum EUiCameraAnimationAttributeType : byte
{
	None,
	Location,
	Rotation,
	ArmLength,
	ArmOffsetLocation,
	ArmOffsetRotation,
	CameraFieldOfView,
	FocalDistance,
	PostProcessBlendWeight,
	Aperture,
	EUiCameraAnimationAttributeType_MAX
}
