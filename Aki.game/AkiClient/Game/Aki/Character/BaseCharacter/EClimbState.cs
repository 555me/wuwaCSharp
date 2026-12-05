using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EClimbState.EClimbState")]
public enum EClimbState : byte
{
	无,
	进入攀爬,
	攀爬中,
	退出攀爬,
	跳下退出,
	EClimbState_MAX
}
