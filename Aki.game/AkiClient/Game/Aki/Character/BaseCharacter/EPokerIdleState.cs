using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EPokerIdleState.EPokerIdleState")]
public enum EPokerIdleState : byte
{
	Normal,
	Disadvantage,
	Advantage,
	EPokerIdleState_MAX
}
