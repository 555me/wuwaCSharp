using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroUtility.EXboxUserPrivilegeOptions")]
public enum EXboxUserPrivilegeOptions : byte
{
	None,
	AllUsers,
	EXboxUserPrivilegeOptions_MAX
}
