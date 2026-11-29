using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroNetwork.EKuroNetworkPingResponseStatus")]
public enum EKuroNetworkPingResponseStatus : byte
{
	Success,
	Error,
	Miss,
	EKuroNetworkPingResponseStatus_MAX
}
