using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/DLSSBlueprint.UDLSSSupport")]
public enum UDLSSSupport : byte
{
	Supported,
	NotSupported,
	NotSupportedIncompatibleHardware,
	NotSupportedDriverOutOfDate,
	NotSupportedOperatingSystemOutOfDate,
	NotSupportedByPlatformAtBuildTime,
	NotSupportedIncompatibleAPICaptureToolActive,
	UDLSSSupport_MAX
}
