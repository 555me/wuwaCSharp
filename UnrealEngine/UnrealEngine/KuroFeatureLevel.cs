using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroFeatureLevel")]
public enum KuroFeatureLevel : byte
{
	ES3_1,
	SM5,
	KuroFeatureLevel_MAX
}
