using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.EKuroCharBodySpecifiedType")]
public enum EKuroCharBodySpecifiedType : byte
{
	All,
	Body,
	Weapon,
	Hulu,
	WeaponAndHulu,
	Other,
	ExtraBody,
	External,
	ECharacterBodySpecifiedType_Max,
	EKuroCharBodySpecifiedType_MAX
}
