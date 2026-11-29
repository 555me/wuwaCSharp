using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillBehaviorLocationForwardType.ESkillBehaviorLocationForwardType")]
public enum ESkillBehaviorLocationForwardType : byte
{
	位置基准目标正方向,
	技能施法者正方向,
	水平面上基准目标朝向技能施法者的方向,
	镜头方向,
	水平面上基准目标朝向前台角色的方向,
	ESkillBehaviorLocationForwardType_MAX
}
