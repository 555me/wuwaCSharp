using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ECustomValueSourceRotator.ECustomValueSourceRotator")]
public enum ECustomValueSourceRotator : byte
{
	固定值,
	表达式,
	技能目标朝向,
	使用者朝向,
	ECustomValueSourceRotator_MAX
}
