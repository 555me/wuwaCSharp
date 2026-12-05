using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Core.Fight;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Core/Fight/EBulletSyncType.EBulletSyncType")]
public enum EBulletSyncType : byte
{
	本地子弹,
	网络同步子弹,
	EBulletSyncType_MAX
}
