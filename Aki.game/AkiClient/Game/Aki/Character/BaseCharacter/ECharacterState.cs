using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ECharacterState.ECharacterState")]
public enum ECharacterState : byte
{
	None,
	休眠,
	出生,
	其他,
	ECharacterState_MAX
}
