using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EAttachmentRule")]
public enum EAttachmentRule : byte
{
	KeepRelative,
	KeepWorld,
	SnapToTarget,
	EAttachmentRule_MAX
}
