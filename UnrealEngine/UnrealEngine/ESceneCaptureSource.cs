using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ESceneCaptureSource")]
public enum ESceneCaptureSource
{
	SCS_SceneColorHDR,
	SCS_SceneColorHDRNoAlpha,
	SCS_FinalColorLDR,
	SCS_SceneColorSceneDepth,
	SCS_SceneDepth,
	SCS_DeviceDepth,
	SCS_Normal,
	SCS_BaseColor,
	SCS_BaseColorAndAO,
	SCS_FinalColorHDR,
	SCS_FinalToneCurveHDR,
	SCS_ShadowDepths,
	SCS_SceneColorHDRAlpha,
	SCS_MAX
}
