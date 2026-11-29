using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/CoreUObject.ESearchDir")]
public enum ESearchDir
{
	FromStart,
	FromEnd,
	ESearchDir_MAX
}
