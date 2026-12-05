using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EBulletType.EBulletType")]
public enum EBulletType : byte
{
	远程子弹,
	瞄准射击子弹,
	近战攻击子弹,
	大范围子弹,
	地刺型子弹,
	EBulletType_MAX
}
