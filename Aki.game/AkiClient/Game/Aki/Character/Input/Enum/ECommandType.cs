using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Input.Enum;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/Input/Enum/ECommandType.ECommandType")]
public enum ECommandType : byte
{
	None,
	Skill,
	Jump,
	Climb,
	Sprint,
	FastSwim,
	FastClimb,
	SwitchCharacter,
	SwitchWalk,
	SendGameplayEvent,
	XaBoost,
	Swallow,
	Drop,
	ECommandType_MAX
}
