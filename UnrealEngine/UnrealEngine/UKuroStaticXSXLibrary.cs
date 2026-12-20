using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroStaticXSXLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroStaticXSXLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroStaticXSXLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroStaticXSXLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroStaticXSXLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool XboxMultiplayerManagerLobbyAddLocalUser(long UserHandle);

	public unsafe static bool XboxMultiplayerManagerJoinLobby(string InviteHandleId, long UserHandle)
	{
		FString InviteHandleId2 = FString.AllocTemp(InviteHandleId);
		bool result = __XboxMultiplayerManagerJoinLobby_Internal(in InviteHandleId2, UserHandle);
		FString.NativeDestruct(&InviteHandleId2);
		return result;
	}

	public unsafe static bool XboxMultiplayerManagerJoinGameWithName(string SessionName, string SessionTemplateName, in TArray<long>? Xuids)
	{
		FString SessionName2 = FString.AllocTemp(SessionName);
		FString SessionTemplateName2 = FString.AllocTemp(SessionTemplateName);
		bool result = __XboxMultiplayerManagerJoinGameWithName_Internal(in SessionName2, in SessionTemplateName2, (Xuids ?? new TArray<long>()).NativePtr);
		FString.NativeDestruct(&SessionName2);
		FString.NativeDestruct(&SessionTemplateName2);
		return result;
	}

	public unsafe static bool XboxMultiplayerManagerJoinGameFromLobby(string SessionTemplateName)
	{
		FString SessionTemplateName2 = FString.AllocTemp(SessionTemplateName);
		bool result = __XboxMultiplayerManagerJoinGameFromLobby_Internal(in SessionTemplateName2);
		FString.NativeDestruct(&SessionTemplateName2);
		return result;
	}

	public static void UpdateXboxMultiplayerActivityRecentPlayersAsync(long UserHandle, in TArray<FXboxRecentPlayerUpdate>? Updates, FOnXboxCallResult? Callback)
	{
		__UpdateXboxMultiplayerActivityRecentPlayersAsync_Internal(UserHandle, (Updates ?? new TArray<FXboxRecentPlayerUpdate>()).NativePtr, Callback?.NativePtr ?? 0);
	}

	public unsafe static void UpdateXboxAchievementAsync(long UserHandle, long Xuid, string AchievementId, int PercentComplete)
	{
		FString AchievementId2 = FString.AllocTemp(AchievementId);
		__UpdateXboxAchievementAsync_Internal(UserHandle, Xuid, in AchievementId2, PercentComplete);
		FString.NativeDestruct(&AchievementId2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnregisterXboxAchievementUpdatedCallback();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnregisterXboxAchievementsCallback();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnregisterFromXboxGameInviteEvent();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool ShowXboxPlayerProfileCard(long LocalUserHandle, long TargetXuid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool ShowXboxMultiplayerActivityGameInvite(long UserHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool ShowKeyBoard(bool State);

	public unsafe static void SetXboxMultiplayerActivityAsync(long UserHandle, long xuid, string ConnectionString, int MaxPlayers, int CurrentPlayers, string GroupId, EXboxMultiplayerActivityJoinRestriction JoinRestriction, bool bAllowCrossPlatformJoin, FOnXboxCallResult? Callback)
	{
		FString ConnectionString2 = FString.AllocTemp(ConnectionString);
		FString GroupId2 = FString.AllocTemp(GroupId);
		__SetXboxMultiplayerActivityAsync_Internal(UserHandle, xuid, in ConnectionString2, MaxPlayers, CurrentPlayers, in GroupId2, JoinRestriction, bAllowCrossPlatformJoin, Callback?.NativePtr ?? 0);
		FString.NativeDestruct(&ConnectionString2);
		FString.NativeDestruct(&GroupId2);
	}

	public unsafe static bool SendXboxMultiplayerActivityInvites(long UserHandle, in TArray<long>? TargetXuids, bool bCrossNetwork, string ConnectionString)
	{
		FString ConnectionString2 = FString.AllocTemp(ConnectionString);
		bool result = __SendXboxMultiplayerActivityInvites_Internal(UserHandle, (TargetXuids ?? new TArray<long>()).NativePtr, bCrossNetwork, in ConnectionString2);
		FString.NativeDestruct(&ConnectionString2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool ResolveXboxPrivilegeWithUi(long UserHandle, EXboxUserPrivilege Privilege, EXboxUserPrivilegeOptions Options);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool ResolveXboxMultiplayerPrivilegeWithUi(long UserHandle);

	public static void RegisterXboxAchievementUpdatedCallback(FOnXboxAchievementUpdated? Callback)
	{
		__RegisterXboxAchievementUpdatedCallback_Internal(Callback?.NativePtr ?? 0);
	}

	public static void RegisterXboxAchievementsCallback(FOnXboxAchievementsReceived? Callback)
	{
		__RegisterXboxAchievementsCallback_Internal(Callback?.NativePtr ?? 0);
	}

	public static bool RegisterForXboxGameInviteEventWithCallback(FOnXboxInviteReceivedDynamic? Callback)
	{
		return __RegisterForXboxGameInviteEventWithCallback_Internal(Callback?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool RegisterForXboxGameInviteEvent();

	public unsafe static bool InitXboxMultiplayerManager(string LobbySessionTemplateName)
	{
		FString LobbySessionTemplateName2 = FString.AllocTemp(LobbySessionTemplateName);
		bool result = __InitXboxMultiplayerManager_Internal(in LobbySessionTemplateName2);
		FString.NativeDestruct(&LobbySessionTemplateName2);
		return result;
	}

	public unsafe static void GetXboxUserPurchaseIdAsync(long UserHandle, string ServiceTicket, string PublisherUserId, FOnXboxUserStoreIdResult? Callback)
	{
		FString ServiceTicket2 = FString.AllocTemp(ServiceTicket);
		FString PublisherUserId2 = FString.AllocTemp(PublisherUserId);
		__GetXboxUserPurchaseIdAsync_Internal(UserHandle, in ServiceTicket2, in PublisherUserId2, Callback?.NativePtr ?? 0);
		FString.NativeDestruct(&ServiceTicket2);
		FString.NativeDestruct(&PublisherUserId2);
	}

	public static FXboxUserIdResult GetXboxUserId(long UserHandle)
	{
		return new FXboxUserIdResult(__GetXboxUserId_Internal(UserHandle), null);
	}

	public unsafe static void GetXboxUserCollectionsIdAsync(long UserHandle, string ServiceTicket, string PublisherUserId, FOnXboxUserStoreIdResult? Callback)
	{
		FString ServiceTicket2 = FString.AllocTemp(ServiceTicket);
		FString PublisherUserId2 = FString.AllocTemp(PublisherUserId);
		__GetXboxUserCollectionsIdAsync_Internal(UserHandle, in ServiceTicket2, in PublisherUserId2, Callback?.NativePtr ?? 0);
		FString.NativeDestruct(&ServiceTicket2);
		FString.NativeDestruct(&PublisherUserId2);
	}

	public unsafe static bool GetXboxUniqueModernGamertag(long UserHandle, ref string OutUniqueModernGamertag)
	{
		FString OutUniqueModernGamertag2 = FString.AllocTemp(OutUniqueModernGamertag);
		bool result = __GetXboxUniqueModernGamertag_Internal(UserHandle, ref OutUniqueModernGamertag2);
		OutUniqueModernGamertag = FString.ToString(in OutUniqueModernGamertag2);
		FString.NativeDestruct(&OutUniqueModernGamertag2);
		return result;
	}

	public unsafe static void GetXboxTokenAndSignatureAsync(long UserHandle, string Url, FOnXboxTokenAndSignatureResult? Callback)
	{
		FString Url2 = FString.AllocTemp(Url);
		__GetXboxTokenAndSignatureAsync_Internal(UserHandle, in Url2, Callback?.NativePtr ?? 0);
		FString.NativeDestruct(&Url2);
	}

	public unsafe static bool GetXboxMultiplayerActivity(long UserHandle, long TargetXuid, ref string OutConnectionString, ref int OutMaxPlayers, ref int OutCurrentPlayers, ref string OutGroupId)
	{
		FString OutConnectionString2 = FString.AllocTemp(OutConnectionString);
		FString OutGroupId2 = FString.AllocTemp(OutGroupId);
		fixed (int* ptr = &OutMaxPlayers)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &OutCurrentPlayers)
			{
				void* ptr4 = ptr3;
				bool result = __GetXboxMultiplayerActivity_Internal(UserHandle, TargetXuid, ref OutConnectionString2, ref OutMaxPlayers, ref OutCurrentPlayers, ref OutGroupId2);
				OutConnectionString = FString.ToString(in OutConnectionString2);
				FString.NativeDestruct(&OutConnectionString2);
				OutGroupId = FString.ToString(in OutGroupId2);
				FString.NativeDestruct(&OutGroupId2);
				return result;
			}
		}
	}

	public unsafe static bool GetXboxModernGamertagSuffix(long UserHandle, ref string OutSuffix)
	{
		FString OutSuffix2 = FString.AllocTemp(OutSuffix);
		bool result = __GetXboxModernGamertagSuffix_Internal(UserHandle, ref OutSuffix2);
		OutSuffix = FString.ToString(in OutSuffix2);
		FString.NativeDestruct(&OutSuffix2);
		return result;
	}

	public unsafe static bool GetXboxModernGamertag(long UserHandle, ref string OutGamertag)
	{
		FString OutGamertag2 = FString.AllocTemp(OutGamertag);
		bool result = __GetXboxModernGamertag_Internal(UserHandle, ref OutGamertag2);
		OutGamertag = FString.ToString(in OutGamertag2);
		FString.NativeDestruct(&OutGamertag2);
		return result;
	}

	public static FXboxGamertagResult GetXboxGamertagForDisplay(long UserHandle, EXboxGamertagComponent Component)
	{
		return new FXboxGamertagResult(__GetXboxGamertagForDisplay_Internal(UserHandle, Component), null);
	}

	public unsafe static bool GetXboxGamertagByType(long UserHandle, EXboxGamertagComponent Component, ref string OutGamertag)
	{
		FString OutGamertag2 = FString.AllocTemp(OutGamertag);
		bool result = __GetXboxGamertagByType_Internal(UserHandle, Component, ref OutGamertag2);
		OutGamertag = FString.ToString(in OutGamertag2);
		FString.NativeDestruct(&OutGamertag2);
		return result;
	}

	public unsafe static bool GetXboxGamertagAllComponents(long UserHandle, ref string OutModernGamertag, ref string OutSuffix, ref string OutUniqueModernGamertag, ref string OutClassicGamertag)
	{
		FString OutModernGamertag2 = FString.AllocTemp(OutModernGamertag);
		FString OutSuffix2 = FString.AllocTemp(OutSuffix);
		FString OutUniqueModernGamertag2 = FString.AllocTemp(OutUniqueModernGamertag);
		FString OutClassicGamertag2 = FString.AllocTemp(OutClassicGamertag);
		bool result = __GetXboxGamertagAllComponents_Internal(UserHandle, ref OutModernGamertag2, ref OutSuffix2, ref OutUniqueModernGamertag2, ref OutClassicGamertag2);
		OutModernGamertag = FString.ToString(in OutModernGamertag2);
		FString.NativeDestruct(&OutModernGamertag2);
		OutSuffix = FString.ToString(in OutSuffix2);
		FString.NativeDestruct(&OutSuffix2);
		OutUniqueModernGamertag = FString.ToString(in OutUniqueModernGamertag2);
		FString.NativeDestruct(&OutUniqueModernGamertag2);
		OutClassicGamertag = FString.ToString(in OutClassicGamertag2);
		FString.NativeDestruct(&OutClassicGamertag2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetXboxDefaultUserHandle(ref long OutUserHandle);

	public unsafe static bool GetXboxClassicGamertag(long UserHandle, ref string OutGamertag)
	{
		FString OutGamertag2 = FString.AllocTemp(OutGamertag);
		bool result = __GetXboxClassicGamertag_Internal(UserHandle, ref OutGamertag2);
		OutGamertag = FString.ToString(in OutGamertag2);
		FString.NativeDestruct(&OutGamertag2);
		return result;
	}

	public static void GetXboxAvoidListAsync(long UserHandle, FOnXboxAvoidListResult? Callback)
	{
		__GetXboxAvoidListAsync_Internal(UserHandle, Callback?.NativePtr ?? 0);
	}

	public static FXboxAvoidListResult GetXboxAvoidList(long UserHandle)
	{
		return new FXboxAvoidListResult(__GetXboxAvoidList_Internal(UserHandle), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetXboxAchievementsAsync(long UserHandle, long Xuid, EXboxAchievementType AchievementType, bool bUnlockedOnly, EXboxAchievementOrderBy OrderBy, int SkipItems, int MaxItems);

	public static FXboxInviteInfo GetLastXboxInviteInfo()
	{
		return new FXboxInviteInfo(__GetLastXboxInviteInfo_Internal(), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void FlushXboxMultiplayerActivityRecentPlayersAsync(long UserHandle);

	public static void DeleteXboxMultiplayerActivityAsync(long UserHandle, FOnXboxCallResult? Callback)
	{
		__DeleteXboxMultiplayerActivityAsync_Internal(UserHandle, Callback?.NativePtr ?? 0);
	}

	public static FXboxMultiplayerPrivilegeResult CheckXboxPrivilege(long UserHandle, EXboxUserPrivilege Privilege, EXboxUserPrivilegeOptions Options)
	{
		return new FXboxMultiplayerPrivilegeResult(__CheckXboxPrivilege_Internal(UserHandle, Privilege, Options), null);
	}

	public static void CheckXboxPermissionAsync(long UserHandle, long TargetXuid, EXboxPermission Permission, FOnXboxPermissionCheckResult? Callback)
	{
		__CheckXboxPermissionAsync_Internal(UserHandle, TargetXuid, Permission, Callback?.NativePtr ?? 0);
	}

	public static FXboxMultiplayerPrivilegeResult CheckXboxMultiplayerPrivilege(long UserHandle)
	{
		return new FXboxMultiplayerPrivilegeResult(__CheckXboxMultiplayerPrivilege_Internal(UserHandle), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __XboxMultiplayerManagerJoinLobby_Internal(in FString InviteHandleId, long UserHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __XboxMultiplayerManagerJoinGameWithName_Internal(in FString SessionName, in FString SessionTemplateName, nint Xuids);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __XboxMultiplayerManagerJoinGameFromLobby_Internal(in FString SessionTemplateName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateXboxMultiplayerActivityRecentPlayersAsync_Internal(long UserHandle, nint Updates, nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateXboxAchievementAsync_Internal(long UserHandle, long Xuid, in FString AchievementId, int PercentComplete);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetXboxMultiplayerActivityAsync_Internal(long UserHandle, long xuid, in FString ConnectionString, int MaxPlayers, int CurrentPlayers, in FString GroupId, EXboxMultiplayerActivityJoinRestriction JoinRestriction, bool bAllowCrossPlatformJoin, nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SendXboxMultiplayerActivityInvites_Internal(long UserHandle, nint TargetXuids, bool bCrossNetwork, in FString ConnectionString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterXboxAchievementUpdatedCallback_Internal(nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterXboxAchievementsCallback_Internal(nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RegisterForXboxGameInviteEventWithCallback_Internal(nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __InitXboxMultiplayerManager_Internal(in FString LobbySessionTemplateName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetXboxUserPurchaseIdAsync_Internal(long UserHandle, in FString ServiceTicket, in FString PublisherUserId, nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetXboxUserId_Internal(long UserHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetXboxUserCollectionsIdAsync_Internal(long UserHandle, in FString ServiceTicket, in FString PublisherUserId, nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetXboxUniqueModernGamertag_Internal(long UserHandle, ref FString OutUniqueModernGamertag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetXboxTokenAndSignatureAsync_Internal(long UserHandle, in FString Url, nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetXboxMultiplayerActivity_Internal(long UserHandle, long TargetXuid, ref FString OutConnectionString, ref int OutMaxPlayers, ref int OutCurrentPlayers, ref FString OutGroupId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetXboxModernGamertagSuffix_Internal(long UserHandle, ref FString OutSuffix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetXboxModernGamertag_Internal(long UserHandle, ref FString OutGamertag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetXboxGamertagForDisplay_Internal(long UserHandle, EXboxGamertagComponent Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetXboxGamertagByType_Internal(long UserHandle, EXboxGamertagComponent Component, ref FString OutGamertag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetXboxGamertagAllComponents_Internal(long UserHandle, ref FString OutModernGamertag, ref FString OutSuffix, ref FString OutUniqueModernGamertag, ref FString OutClassicGamertag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetXboxClassicGamertag_Internal(long UserHandle, ref FString OutGamertag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetXboxAvoidListAsync_Internal(long UserHandle, nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetXboxAvoidList_Internal(long UserHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLastXboxInviteInfo_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeleteXboxMultiplayerActivityAsync_Internal(long UserHandle, nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CheckXboxPrivilege_Internal(long UserHandle, EXboxUserPrivilege Privilege, EXboxUserPrivilegeOptions Options);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CheckXboxPermissionAsync_Internal(long UserHandle, long TargetXuid, EXboxPermission Permission, nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CheckXboxMultiplayerPrivilege_Internal(long UserHandle);

	static UKuroStaticXSXLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroStaticXSXLibrary");
	}

	protected UKuroStaticXSXLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
