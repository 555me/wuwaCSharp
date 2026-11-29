using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.UISpriteFillMethod")]
public enum UISpriteFillMethod : byte
{
	Horizontal,
	Vertical,
	Radial90,
	Radial180,
	Radial360,
	UISpriteFillMethod_MAX
}
