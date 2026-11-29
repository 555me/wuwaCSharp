using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroUtility.EXboxAchievementOrderBy")]
public enum EXboxAchievementOrderBy : byte
{
	DefaultOrder,
	TitleId,
	UnlockTime,
	EXboxAchievementOrderBy_MAX
}
