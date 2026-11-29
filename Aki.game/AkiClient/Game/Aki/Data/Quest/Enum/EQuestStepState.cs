using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Quest.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Data/Quest/Enum/EQuestStepState.EQuestStepState")]
public enum EQuestStepState : byte
{
	未激活,
	可接取,
	进行中,
	已完成,
	已删除,
	EQuestStepState_MAX
}
