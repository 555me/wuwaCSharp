using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.Culture")]
public enum Culture : byte
{
	en,
	fr,
	it,
	de,
	es,
	es_419,
	ru,
	pl,
	ar,
	ko,
	ja,
	zh_Hans,
	zh_Hant,
	tr,
	pt,
	pt_BR,
	id,
	vi,
	th,
	Culture_MAX
}
