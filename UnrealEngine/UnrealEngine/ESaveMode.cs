using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/TASdkPlugin.ESaveMode")]
public enum ESaveMode : byte
{
	None_Save,
	SaveGame,
	Sqlite,
	ESaveMode_MAX
}
