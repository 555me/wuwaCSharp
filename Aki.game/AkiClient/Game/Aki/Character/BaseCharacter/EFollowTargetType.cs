using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EFollowTargetType.EFollowTargetType")]
public enum EFollowTargetType : byte
{
	玩家当前控制角色,
	伴生物召唤者,
	指定实体,
	玩家当前载具,
	EFollowTargetType_MAX
}
