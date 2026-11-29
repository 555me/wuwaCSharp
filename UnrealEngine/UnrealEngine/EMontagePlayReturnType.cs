using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EMontagePlayReturnType")]
public enum EMontagePlayReturnType : byte
{
	MontageLength,
	Duration,
	EMontagePlayReturnType_MAX
}
