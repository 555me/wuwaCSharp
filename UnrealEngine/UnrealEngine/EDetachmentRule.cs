using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EDetachmentRule")]
public enum EDetachmentRule : byte
{
	KeepRelative,
	KeepWorld,
	EDetachmentRule_MAX
}
