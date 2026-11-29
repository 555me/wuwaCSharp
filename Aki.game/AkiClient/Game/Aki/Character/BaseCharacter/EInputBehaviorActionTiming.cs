using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EInputBehaviorActionTiming.EInputBehaviorActionTiming")]
public enum EInputBehaviorActionTiming : byte
{
	立即执行,
	等待ANS完成时执行,
	EInputBehaviorActionTiming_MAX
}
