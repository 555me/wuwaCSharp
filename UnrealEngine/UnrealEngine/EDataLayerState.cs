using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EDataLayerState")]
public enum EDataLayerState : byte
{
	Unloaded,
	Loaded,
	Activated,
	EDataLayerState_MAX
}
