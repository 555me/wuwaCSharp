using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroDataBag.EConfigApplyType")]
public enum EConfigApplyType : byte
{
	Override,
	Additive,
	Multiply,
	EConfigApplyType_MAX
}
