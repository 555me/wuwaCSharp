using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/EBulletFollowType.EBulletFollowType")]
public enum EBulletFollowType : byte
{
	跟随骨骼,
	固定位置,
	攻击者锁定拉伸,
	跟随骨骼位置旋转,
	跟随父子弹特效骨骼,
	EBulletFollowType_MAX
}
