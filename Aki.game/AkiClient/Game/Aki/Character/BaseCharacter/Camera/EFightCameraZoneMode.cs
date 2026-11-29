using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/EFightCameraZoneMode.EFightCameraZoneMode")]
public enum EFightCameraZoneMode : byte
{
	None,
	Soar,
	Vehicle,
	Motor,
	Horizontal,
	Character,
	Flower,
	EFightCameraZoneMode_MAX
}
