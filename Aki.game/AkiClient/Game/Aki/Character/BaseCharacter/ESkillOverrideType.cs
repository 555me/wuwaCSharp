using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillOverrideType.ESkillOverrideType")]
public enum ESkillOverrideType : byte
{
	默认,
	覆盖受击,
	覆盖弹反,
	覆盖破弱,
	顶级,
	ESkillOverrideType_MAX
}
