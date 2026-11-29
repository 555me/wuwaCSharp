using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillBehaviorComparisonLogic.ESkillBehaviorComparisonLogic")]
public enum ESkillBehaviorComparisonLogic : byte
{
	Greater,
	GreaterEqual,
	Equal,
	Less,
	LessEqual,
	Range,
	ESkillBehaviorComparisonLogic_MAX
}
