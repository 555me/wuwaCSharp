using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EBornRotateType.EBornRotateType")]
public enum EBornRotateType : byte
{
	保持自身,
	同步玩家当前角色,
	朝向镜头前一定距离,
	EBornRotateType_MAX
}
