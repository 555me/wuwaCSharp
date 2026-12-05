using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ECustomValueSourceVector.ECustomValueSourceVector")]
public enum ECustomValueSourceVector : byte
{
	固定值,
	表达式,
	技能目标位置,
	使用者位置,
	使用者朝技能目标标准向量,
	使用者朝技能目标水平标准向量,
	使用者前向量,
	使用者右向量,
	使用者上向量,
	技能目标前向量,
	技能目标右向量,
	技能目标上向量,
	ECustomValueSourceVector_MAX
}
