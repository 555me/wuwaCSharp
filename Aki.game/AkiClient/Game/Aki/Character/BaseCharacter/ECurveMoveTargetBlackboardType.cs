using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ECurveMoveTargetBlackboardType.ECurveMoveTargetBlackboardType")]
public enum ECurveMoveTargetBlackboardType : byte
{
	Entity,
	EntityId,
	CreatureDataId,
	LocationVector,
	ECurveMoveTargetBlackboardType_MAX
}
