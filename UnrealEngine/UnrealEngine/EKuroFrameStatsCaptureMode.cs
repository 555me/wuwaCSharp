using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EKuroFrameStatsCaptureMode")]
public enum EKuroFrameStatsCaptureMode
{
	KFS_CAPTURE_JSON,
	KFS_CAPTURE_RAW,
	KFS_CAPTURE_MAX
}
