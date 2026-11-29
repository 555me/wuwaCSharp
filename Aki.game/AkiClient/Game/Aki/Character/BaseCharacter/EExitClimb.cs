using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EExitClimb.EExitClimb")]
public enum EExitClimb : byte
{
	跳下退出,
	入水退出,
	到顶退出,
	到底退出,
	蹬墙退出,
	未知方式,
	跑墙退出,
	地面登上,
	冲刺跨越远,
	冲刺跨越近,
	反斜登顶,
	EExitClimb_MAX
}
