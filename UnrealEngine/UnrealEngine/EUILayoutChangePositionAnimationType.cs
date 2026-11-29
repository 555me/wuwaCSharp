using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EUILayoutChangePositionAnimationType")]
public enum EUILayoutChangePositionAnimationType : byte
{
	Immediately,
	EaseAnimation,
	EUILayoutChangePositionAnimationType_MAX
}
