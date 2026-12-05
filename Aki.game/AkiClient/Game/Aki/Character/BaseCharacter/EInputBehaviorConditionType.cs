using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EInputBehaviorConditionType.EInputBehaviorConditionType")]
public enum EInputBehaviorConditionType : byte
{
	按键未按下,
	按键按下,
	按键抬起,
	按键持续按住,
	施法者Tag检测,
	施法者属性检测,
	是否有技能目标,
	EInputBehaviorConditionType_MAX
}
