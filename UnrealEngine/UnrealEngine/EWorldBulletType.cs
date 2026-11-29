using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroBulletCore.EWorldBulletType")]
public enum EWorldBulletType : byte
{
	LongRange,
	AimedShot,
	CloseCombat,
	LargeArea,
	GroundSpike,
	EWorldBulletType_MAX
}
