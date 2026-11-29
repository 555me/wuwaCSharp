using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EPawnChannel.EPawnChannel")]
public enum EPawnChannel : byte
{
	All,
	Pawn,
	PawnPlayer,
	PawnMonster,
	EPawnChannel_MAX
}
