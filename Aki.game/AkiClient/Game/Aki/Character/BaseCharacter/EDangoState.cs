using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EDangoState.EDangoState")]
public enum EDangoState : byte
{
	Stand,
	ActionPerform,
	MoveJump,
	EDangoState_MAX
}
