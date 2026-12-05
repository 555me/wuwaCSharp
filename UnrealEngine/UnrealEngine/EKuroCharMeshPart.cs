using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.EKuroCharMeshPart")]
public enum EKuroCharMeshPart : byte
{
	Bangs,
	Hair,
	Head,
	Face,
	Eye,
	Body,
	Up,
	Down,
	Leg,
	Cloth,
	Skirt,
	Star,
	Core,
	Hand,
	Wings,
	Prop,
	Weapon,
	ECharacterMeshPart_Max,
	EKuroCharMeshPart_MAX
}
