using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Monster.Common;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/Monster/Common/EAiLevelVarSource.EAiLevelVarSource")]
public enum EAiLevelVarSource : byte
{
	Global,
	SelfEntity,
	OtherEntity,
	Quest,
	LevelPlay,
	EAiLevelVarSource_MAX
}
