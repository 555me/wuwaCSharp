using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EHitAnim.EHitAnim")]
public enum EHitAnim : byte
{
	轻左,
	轻右,
	重左,
	重右,
	击飞,
	击倒,
	压制,
	被弹反,
	轻前,
	轻后,
	重前,
	重后,
	被破弱,
	EHitAnim_MAX
}
