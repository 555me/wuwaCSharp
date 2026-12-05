using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ECharParentMoveState.ECharParentMoveState")]
public enum ECharParentMoveState : byte
{
	地面状态,
	攀爬状态,
	空中状态,
	水中状态,
	滑雪状态,
	载具状态,
	ECharParentMoveState_MAX
}
