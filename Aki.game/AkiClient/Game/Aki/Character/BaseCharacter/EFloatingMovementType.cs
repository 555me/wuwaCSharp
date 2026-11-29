using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EFloatingMovementType.EFloatingMovementType")]
public enum EFloatingMovementType : byte
{
	None,
	Floating,
	Rise,
	Drop,
	Walk,
	EFloatingMovementType_MAX
}
