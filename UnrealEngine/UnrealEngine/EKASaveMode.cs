using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KRDataAnalyticsPlugin.EKASaveMode")]
public enum EKASaveMode : byte
{
	None_Save,
	SaveGame,
	Sqlite,
	EKASaveMode_MAX
}
