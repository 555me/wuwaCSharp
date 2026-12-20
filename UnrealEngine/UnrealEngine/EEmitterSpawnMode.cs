using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroBulletCore.EEmitterSpawnMode")]
public enum EEmitterSpawnMode : byte
{
	AtPatternStart,
	DelayAfterEmitterStart,
	OnEmitterFinished,
	OnEmitterFireCountExhausted,
	EEmitterSpawnMode_MAX
}
