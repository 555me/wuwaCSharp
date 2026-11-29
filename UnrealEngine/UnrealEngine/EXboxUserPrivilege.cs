using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroUtility.EXboxUserPrivilege")]
public enum EXboxUserPrivilege : byte
{
	CrossPlay,
	Clubs,
	Sessions,
	Broadcast,
	ManageProfilePrivacy,
	GameDvr,
	MultiplayerParties,
	CloudManageSession,
	CloudJoinSession,
	CloudSavedGames,
	SocialNetworkSharing,
	UserGeneratedContent,
	Communications,
	Multiplayer,
	AddFriends,
	EXboxUserPrivilege_MAX
}
