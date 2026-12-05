using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMovement.ETriggerAreaType")]
public enum ETriggerAreaType : byte
{
	Water,
	Other,
	ETriggerAreaType_MAX
}
