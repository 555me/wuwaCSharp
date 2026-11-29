using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSimpleCombat.EKSC_OperateType")]
public enum EKSC_OperateType : byte
{
	OnPress,
	OnRelease,
	OnHold,
	AutoCast,
	EKSC_MAX
}
