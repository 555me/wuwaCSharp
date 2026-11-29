using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroGameBudget.ESignificanceGroup")]
public enum ESignificanceGroup : byte
{
	Idle,
	Low,
	Middle,
	High,
	Critical,
	ESignificanceGroup_MAX
}
