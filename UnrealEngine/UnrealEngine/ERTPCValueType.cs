using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/AkAudio.ERTPCValueType")]
public enum ERTPCValueType : byte
{
	Default,
	Global,
	GameObject,
	PlayingID,
	Unavailable,
	ERTPCValueType_MAX
}
