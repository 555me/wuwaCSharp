using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.UISpriteType")]
public enum UISpriteType : byte
{
	Normal,
	Sliced,
	SlicedFrame,
	Tiled,
	Filled,
	FilledSliced,
	FilledSlicedFrame,
	SliceEx,
	FillStartEnd,
	FillStartEndEx,
	FilledSlicedScaleCenter,
	UISpriteType_MAX
}
