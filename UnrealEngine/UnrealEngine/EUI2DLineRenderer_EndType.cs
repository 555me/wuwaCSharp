using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EUI2DLineRenderer_EndType")]
public enum EUI2DLineRenderer_EndType : byte
{
	None,
	Cap,
	ConnectStartAndEnd,
	EUI2DLineRenderer_MAX
}
