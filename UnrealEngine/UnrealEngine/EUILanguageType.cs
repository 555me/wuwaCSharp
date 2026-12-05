using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EUILanguageType")]
public enum EUILanguageType : byte
{
	Zh,
	En,
	Ja,
	Ko,
	Ru,
	Zht,
	De,
	Es,
	Pt,
	Id,
	Fr,
	Vi,
	Th,
	EUILanguageType_MAX
}
