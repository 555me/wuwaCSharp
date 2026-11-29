using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroGameBudget.EGameBudgetAllocatorGlobalMode")]
public enum EGameBudgetAllocatorGlobalMode : byte
{
	GBA_GlobalMode_Normal,
	GBA_GlobalMode_Fighting,
	GBA_GlobalMode_Cutscene,
	GBA_GlobalMode_Num,
	GBA_GlobalMode_MAX
}
