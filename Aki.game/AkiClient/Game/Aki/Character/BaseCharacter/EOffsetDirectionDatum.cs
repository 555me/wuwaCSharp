using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EOffsetDirectionDatum.EOffsetDirectionDatum")]
public enum EOffsetDirectionDatum : byte
{
	User,
	TargetPosition,
	UserToTarget,
	EOffsetDirectionDatum_MAX
}
