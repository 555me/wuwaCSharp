using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.UITextureType")]
public enum UITextureType : byte
{
	Normal,
	Sliced,
	SlicedFrame,
	Tiled,
	Filled,
	SlicedEx,
	UITextureType_MAX
}
