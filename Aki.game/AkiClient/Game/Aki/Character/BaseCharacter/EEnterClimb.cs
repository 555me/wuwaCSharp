using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EEnterClimb.EEnterClimb")]
public enum EEnterClimb : byte
{
	空中进入,
	水中进入,
	地面上爬进入,
	崖顶下爬进入,
	技能进入,
	EEnterClimb_MAX
}
