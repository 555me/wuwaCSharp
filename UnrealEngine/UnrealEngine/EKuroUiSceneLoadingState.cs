using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.EKuroUiSceneLoadingState")]
public enum EKuroUiSceneLoadingState : byte
{
	NotLoaded,
	Loading,
	LoadedNotVisible,
	LoadedAndVisible,
	EKuroUiSceneLoadingState_MAX
}
