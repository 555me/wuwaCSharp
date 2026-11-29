using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EMovementProcessDirection.EMovementProcessDirection")]
public enum EMovementProcessDirection : byte
{
	None,
	AlongTrack,
	TowardsTarget,
	EMovementProcessDirection_MAX
}
