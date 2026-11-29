using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillEffectType.ESkillEffectType")]
public enum ESkillEffectType : byte
{
	None,
	EndEffect,
	DestroyEffect,
	ESkillEffectType_MAX
}
