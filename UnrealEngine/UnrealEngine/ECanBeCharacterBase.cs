using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ECanBeCharacterBase")]
public enum ECanBeCharacterBase
{
	ECB_No,
	ECB_Yes,
	ECB_Owner,
	ECB_MAX
}
