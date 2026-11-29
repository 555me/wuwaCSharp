using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EKuroNetMode")]
public enum EKuroNetMode
{
	KNM_Original,
	KNM_Net,
	KNM_Max,
	KNM_MAX
}
