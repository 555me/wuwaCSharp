using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EUIGuideMarkType")]
public enum EUIGuideMarkType : byte
{
	Parent,
	Route,
	Child,
	ChildWithoutRoute,
	EUIGuideMarkType_MAX
}
