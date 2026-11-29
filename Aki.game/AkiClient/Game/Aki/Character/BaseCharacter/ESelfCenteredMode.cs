using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESelfCenteredMode.ESelfCenteredMode")]
public enum ESelfCenteredMode : byte
{
	None,
	Blueprint,
	Gameplay,
	LevelEvent,
	GM,
	Skill,
	ESelfCenteredMode_MAX
}
