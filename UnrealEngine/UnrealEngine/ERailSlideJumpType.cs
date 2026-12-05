using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAnim.ERailSlideJumpType")]
public enum ERailSlideJumpType : byte
{
	Left,
	Mid,
	Right,
	ERailSlideJumpType_MAX
}
