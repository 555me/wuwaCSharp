using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSDK.EPaymentType")]
public enum EPaymentType : byte
{
	Success = 1,
	Fail,
	Cancel,
	EPaymentType_MAX
}
