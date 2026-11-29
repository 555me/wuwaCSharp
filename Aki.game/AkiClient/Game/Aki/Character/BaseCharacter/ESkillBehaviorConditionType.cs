using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillBehaviorConditionType.ESkillBehaviorConditionType")]
public enum ESkillBehaviorConditionType : byte
{
	是否有技能目标,
	与技能目标锁定点距离,
	与技能目标锁定点角度,
	施法者标签检测,
	施法者属性检测,
	空中高度检测,
	与技能目标锁定点高度,
	是否有技能目标和是否战斗单位,
	是否有摇杆输入,
	ESkillBehaviorConditionType_MAX
}
