using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAnim.ERailSlideAnimType")]
public enum ERailSlideAnimType : byte
{
	Normal,
	SlopeSlide,
	SwordRiding,
	ERailSlideAnimType_MAX
}
