using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillBehaviorRestrictType.ESkillBehaviorRestrictType")]
public enum ESkillBehaviorRestrictType : byte
{
	小队前台角色当前位置,
	技能施法者当前位置,
	技能施法者出生位置_怪物专用_,
	ESkillBehaviorRestrictType_MAX
}
