using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroGameplayUI.EDamageFormatType")]
public enum EDamageFormatType : byte
{
	Default,
	Pinball,
	DangoBrawl,
	EDamageFormatType_MAX
}
