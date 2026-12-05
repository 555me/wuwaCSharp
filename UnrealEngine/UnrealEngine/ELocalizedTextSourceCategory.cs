using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/CoreUObject.ELocalizedTextSourceCategory")]
public enum ELocalizedTextSourceCategory : byte
{
	Game,
	Engine,
	Editor,
	ELocalizedTextSourceCategory_MAX
}
