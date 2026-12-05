using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Input.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/Input/Enum/EInputState.EInputState")]
public enum EInputState : byte
{
	None,
	Press,
	Release,
	Hold,
	EInputState_MAX
}
