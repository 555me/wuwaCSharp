using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/StreamlineBlueprint.EStreamlineFeatureSupport")]
public enum EStreamlineFeatureSupport : byte
{
	Supported,
	NotSupported,
	NotSupportedIncompatibleHardware,
	NotSupportedDriverOutOfDate,
	NotSupportedOperatingSystemOutOfDate,
	NotSupportedHardewareSchedulingDisabled,
	NotSupportedByRHI,
	NotSupportedByPlatformAtBuildTime,
	NotSupportedIncompatibleAPICaptureToolActive,
	EStreamlineFeatureSupport_MAX
}
