using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Character/MaterialContainer/ECharacterSlotType.ECharacterSlotType")]
public enum ECharacterSlotType : byte
{
	Error,
	Body,
	Outline,
	EyeMask,
	HairEyeTransparent,
	FaceShadow,
	ECharacterSlotType_MAX
}
