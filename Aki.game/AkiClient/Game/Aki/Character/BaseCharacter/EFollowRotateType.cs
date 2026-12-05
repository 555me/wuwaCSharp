using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EFollowRotateType.EFollowRotateType")]
public enum EFollowRotateType : byte
{
	朝向镜头前一定距离,
	朝向指定实体,
	同步指定实体,
	朝向自身技能目标,
	EFollowRotateType_MAX
}
