using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/CoreUObject.ESearchCase")]
public enum ESearchCase
{
	CaseSensitive,
	IgnoreCase,
	ESearchCase_MAX
}
