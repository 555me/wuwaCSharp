using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Renderer.EKuroCaptureSceneColorType")]
public enum EKuroCaptureSceneColorType : byte
{
	KCSCT_Default,
	KCSCT_ShouAnRen,
	KCSCT_Chun,
	KCSCT_Tideng,
	KCSCT_MAX
}
