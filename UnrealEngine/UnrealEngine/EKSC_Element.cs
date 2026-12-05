using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSimpleCombat.EKSC_Element")]
public enum EKSC_Element : byte
{
	Physical,
	Ice,
	Fire,
	Thunder,
	Wind,
	Light,
	Dark,
	SpecialElement1,
	SpecialElement2,
	SpecialElement3,
	SpecialElement4,
	SpecialElement5,
	ElementTypeMax,
	EKSC_MAX
}
