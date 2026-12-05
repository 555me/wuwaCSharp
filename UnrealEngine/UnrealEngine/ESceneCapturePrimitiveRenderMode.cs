using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ESceneCapturePrimitiveRenderMode")]
public enum ESceneCapturePrimitiveRenderMode : byte
{
	PRM_LegacySceneCapture,
	PRM_RenderScenePrimitives,
	PRM_UseShowOnlyList,
	PRM_MAX
}
