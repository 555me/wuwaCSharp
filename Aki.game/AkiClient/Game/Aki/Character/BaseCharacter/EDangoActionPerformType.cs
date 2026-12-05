using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EDangoActionPerformType.EDangoActionPerformType")]
public enum EDangoActionPerformType : byte
{
	原地跳跃,
	比赛胜利,
	欢呼,
	成功,
	失败,
	原地欢呼,
	EDangoActionPerformType_MAX
}
