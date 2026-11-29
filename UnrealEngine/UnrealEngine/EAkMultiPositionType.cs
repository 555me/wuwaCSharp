using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/AkAudio.EAkMultiPositionType")]
public enum EAkMultiPositionType : byte
{
	SingleSource,
	MultiSources,
	MultiDirections,
	EAkMultiPositionType_MAX
}
