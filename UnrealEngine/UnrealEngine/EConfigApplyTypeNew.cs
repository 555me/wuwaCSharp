using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroDataBag.EConfigApplyTypeNew")]
public enum EConfigApplyTypeNew : byte
{
	Override,
	Additive,
	Multiply,
	EConfigApplyTypeNew_MAX
}
