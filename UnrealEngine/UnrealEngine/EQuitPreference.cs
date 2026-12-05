using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EQuitPreference")]
public enum EQuitPreference
{
	Quit,
	Background,
	EQuitPreference_MAX
}
