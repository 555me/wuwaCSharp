using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/CoreUObject.EPropertyAccessChangeNotifyMode")]
public enum EPropertyAccessChangeNotifyMode : byte
{
	Default,
	Never,
	Always,
	EPropertyAccessChangeNotifyMode_MAX
}
