using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EButtonAudioStateTransferType")]
public enum EButtonAudioStateTransferType : byte
{
	None,
	NormalToHighLight,
	HighlightToNormal,
	HighLightToPress,
	PressToRelease,
	DisabledPress,
	EButtonAudioStateTransferType_MAX
}
