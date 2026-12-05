using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillBehaviorLocationType.ESkillBehaviorLocationType")]
public enum ESkillBehaviorLocationType : byte
{
	技能施法者,
	技能目标锁定点,
	当前小队锁定目标,
	小队当前角色,
	召唤者_伴生物专用_,
	当前小队摄像机,
	黑板位置,
	子弹位置,
	伴生物位置,
	ESkillBehaviorLocationType_MAX
}
