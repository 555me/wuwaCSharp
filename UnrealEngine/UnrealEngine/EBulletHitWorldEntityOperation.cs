using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroBullet.EBulletHitWorldEntityOperation")]
public enum EBulletHitWorldEntityOperation : byte
{
	AddBuff,
	Hit,
	DodgeBullet,
	AddBuffWithRef,
	RemoveBuffWithRef,
	EBulletHitWorldEntityOperation_MAX
}
