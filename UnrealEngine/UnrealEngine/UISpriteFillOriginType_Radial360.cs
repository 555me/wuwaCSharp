using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.UISpriteFillOriginType_Radial360")]
public enum UISpriteFillOriginType_Radial360 : byte
{
	Bottom,
	Right,
	Top,
	Left,
	UISpriteFillOriginType_MAX
}
