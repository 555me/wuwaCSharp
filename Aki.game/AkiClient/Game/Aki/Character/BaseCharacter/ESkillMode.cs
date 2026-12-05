using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillMode.ESkillMode")]
public enum ESkillMode : byte
{
	Simple,
	GameplayAbility,
	Code,
	ESkillMode_MAX
}
