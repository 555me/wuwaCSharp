using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroUtility.EXboxMultiplayerActivityJoinRestriction")]
public enum EXboxMultiplayerActivityJoinRestriction : byte
{
	Activity_Public,
	Activity_InviteOnly,
	Activity_Followed,
	Activity_MAX
}
