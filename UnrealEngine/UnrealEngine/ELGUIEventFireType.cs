using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.ELGUIEventFireType")]
public enum ELGUIEventFireType : byte
{
	TargetActorAndAllItsComponents,
	OnlyTargetComponent,
	OnlyTargetActor,
	ELGUIEventFireType_MAX
}
