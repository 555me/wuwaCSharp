using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroUtility.ECollectActorType")]
public enum ECollectActorType : byte
{
	Default,
	UI,
	ECollectActorType_MAX
}
