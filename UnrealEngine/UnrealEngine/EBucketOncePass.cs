using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroGameBudget.EBucketOncePass")]
public enum EBucketOncePass : byte
{
	Early,
	Guarantee,
	Optional,
	EBucketOncePass_MAX
}
