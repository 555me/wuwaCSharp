using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroUtility.EXboxAchievementType")]
public enum EXboxAchievementType : byte
{
	Unknown,
	All,
	Persistent,
	Challenge,
	EXboxAchievementType_MAX
}
