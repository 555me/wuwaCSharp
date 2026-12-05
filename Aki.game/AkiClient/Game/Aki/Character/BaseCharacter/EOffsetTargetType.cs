using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EOffsetTargetType.EOffsetTargetType")]
public enum EOffsetTargetType : byte
{
	自身,
	玩家当前角色,
	EOffsetTargetType_MAX
}
