using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EBulletHitDirectionType.EBulletHitDirectionType")]
public enum EBulletHitDirectionType : byte
{
	以子弹发射者和被击者位置,
	以子弹中心和被击者位置,
	EBulletHitDirectionType_MAX
}
