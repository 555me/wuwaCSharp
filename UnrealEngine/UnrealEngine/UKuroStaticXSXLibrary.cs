using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroStaticXSXLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroStaticXSXLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __XboxMultiplayerManagerLobbyAddLocalUser_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __XboxMultiplayerManagerJoinLobby_FunctionParams
	{
		[FieldOffset(0)]
		public FString InviteHandleId;

		[FieldOffset(16)]
		public long UserHandle;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __XboxMultiplayerManagerJoinGameWithName_FunctionParams
	{
		[FieldOffset(0)]
		public FString SessionName;

		[FieldOffset(16)]
		public FString SessionTemplateName;

		[FieldOffset(32)]
		public byte Xuids;

		[FieldOffset(48)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __XboxMultiplayerManagerJoinGameFromLobby_FunctionParams
	{
		[FieldOffset(0)]
		public FString SessionTemplateName;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __UpdateXboxMultiplayerActivityRecentPlayersAsync_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public byte Updates;

		[FieldOffset(24)]
		public byte Callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __UpdateXboxAchievementAsync_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public long Xuid;

		[FieldOffset(16)]
		public FString AchievementId;

		[FieldOffset(32)]
		public int PercentComplete;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __ShowXboxPlayerProfileCard_FunctionParams
	{
		[FieldOffset(0)]
		public long LocalUserHandle;

		[FieldOffset(8)]
		public long TargetXuid;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ShowXboxMultiplayerActivityGameInvite_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __ShowKeyBoard_FunctionParams
	{
		[FieldOffset(0)]
		public bool State;

		[FieldOffset(1)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __SetXboxMultiplayerActivityAsync_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public long xuid;

		[FieldOffset(16)]
		public FString ConnectionString;

		[FieldOffset(32)]
		public int MaxPlayers;

		[FieldOffset(36)]
		public int CurrentPlayers;

		[FieldOffset(40)]
		public FString GroupId;

		[FieldOffset(56)]
		public EXboxMultiplayerActivityJoinRestriction JoinRestriction;

		[FieldOffset(57)]
		public bool bAllowCrossPlatformJoin;

		[FieldOffset(64)]
		public byte Callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __SendXboxMultiplayerActivityInvites_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public byte TargetXuids;

		[FieldOffset(24)]
		public bool bCrossNetwork;

		[FieldOffset(32)]
		public FString ConnectionString;

		[FieldOffset(48)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ResolveXboxPrivilegeWithUi_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public EXboxUserPrivilege Privilege;

		[FieldOffset(9)]
		public EXboxUserPrivilegeOptions Options;

		[FieldOffset(10)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ResolveXboxMultiplayerPrivilegeWithUi_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __RegisterXboxAchievementUpdatedCallback_FunctionParams
	{
		[FieldOffset(0)]
		public byte Callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __RegisterXboxAchievementsCallback_FunctionParams
	{
		[FieldOffset(0)]
		public byte Callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __RegisterForXboxGameInviteEventWithCallback_FunctionParams
	{
		[FieldOffset(0)]
		public byte Callback;

		[FieldOffset(40)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __RegisterForXboxGameInviteEvent_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __InitXboxMultiplayerManager_FunctionParams
	{
		[FieldOffset(0)]
		public FString LobbySessionTemplateName;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetXboxUserPurchaseIdAsync_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public FString ServiceTicket;

		[FieldOffset(24)]
		public FString PublisherUserId;

		[FieldOffset(40)]
		public byte Callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetXboxUserId_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetXboxUserCollectionsIdAsync_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public FString ServiceTicket;

		[FieldOffset(24)]
		public FString PublisherUserId;

		[FieldOffset(40)]
		public byte Callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetXboxUniqueModernGamertag_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public FString OutUniqueModernGamertag;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __GetXboxTokenAndSignatureAsync_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public FString Url;

		[FieldOffset(24)]
		public byte Callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __GetXboxMultiplayerActivity_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public long TargetXuid;

		[FieldOffset(16)]
		public FString OutConnectionString;

		[FieldOffset(32)]
		public int OutMaxPlayers;

		[FieldOffset(36)]
		public int OutCurrentPlayers;

		[FieldOffset(40)]
		public FString OutGroupId;

		[FieldOffset(56)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetXboxModernGamertagSuffix_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public FString OutSuffix;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetXboxModernGamertag_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public FString OutGamertag;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetXboxGamertagForDisplay_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public EXboxGamertagComponent Component;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetXboxGamertagByType_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public EXboxGamertagComponent Component;

		[FieldOffset(16)]
		public FString OutGamertag;

		[FieldOffset(32)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetXboxGamertagAllComponents_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public FString OutModernGamertag;

		[FieldOffset(24)]
		public FString OutSuffix;

		[FieldOffset(40)]
		public FString OutUniqueModernGamertag;

		[FieldOffset(56)]
		public FString OutClassicGamertag;

		[FieldOffset(72)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetXboxDefaultUserHandle_FunctionParams
	{
		[FieldOffset(0)]
		public long OutUserHandle;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetXboxClassicGamertag_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public FString OutGamertag;

		[FieldOffset(24)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetXboxAvoidListAsync_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public byte Callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetXboxAvoidList_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetXboxAchievementsAsync_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public long Xuid;

		[FieldOffset(16)]
		public EXboxAchievementType AchievementType;

		[FieldOffset(17)]
		public bool bUnlockedOnly;

		[FieldOffset(18)]
		public EXboxAchievementOrderBy OrderBy;

		[FieldOffset(20)]
		public int SkipItems;

		[FieldOffset(24)]
		public int MaxItems;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __GetLastXboxInviteInfo_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __FlushXboxMultiplayerActivityRecentPlayersAsync_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __DeleteXboxMultiplayerActivityAsync_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public byte Callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CheckXboxPrivilege_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public EXboxUserPrivilege Privilege;

		[FieldOffset(9)]
		public EXboxUserPrivilegeOptions Options;

		[FieldOffset(12)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __CheckXboxPermissionAsync_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public long TargetXuid;

		[FieldOffset(16)]
		public EXboxPermission Permission;

		[FieldOffset(24)]
		public byte Callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CheckXboxMultiplayerPrivilege_FunctionParams
	{
		[FieldOffset(0)]
		public long UserHandle;

		[FieldOffset(8)]
		public byte __Result;
	}

	public new const string __ObjectPath = "/Script/KuroUtility.KuroStaticXSXLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __XboxMultiplayerManagerLobbyAddLocalUser_NativeFunctionPtr;

	private static nint __XboxMultiplayerManagerJoinLobby_NativeFunctionPtr;

	private static nint __XboxMultiplayerManagerJoinGameWithName_NativeFunctionPtr;

	private static nint __XboxMultiplayerManagerJoinGameFromLobby_NativeFunctionPtr;

	private static nint __UpdateXboxMultiplayerActivityRecentPlayersAsync_NativeFunctionPtr;

	private static nint __UpdateXboxAchievementAsync_NativeFunctionPtr;

	private static nint __UnregisterXboxAchievementUpdatedCallback_NativeFunctionPtr;

	private static nint __UnregisterXboxAchievementsCallback_NativeFunctionPtr;

	private static nint __UnregisterFromXboxGameInviteEvent_NativeFunctionPtr;

	private static nint __ShowXboxPlayerProfileCard_NativeFunctionPtr;

	private static nint __ShowXboxMultiplayerActivityGameInvite_NativeFunctionPtr;

	private static nint __ShowKeyBoard_NativeFunctionPtr;

	private static nint __SetXboxMultiplayerActivityAsync_NativeFunctionPtr;

	private static nint __SendXboxMultiplayerActivityInvites_NativeFunctionPtr;

	private static nint __ResolveXboxPrivilegeWithUi_NativeFunctionPtr;

	private static nint __ResolveXboxMultiplayerPrivilegeWithUi_NativeFunctionPtr;

	private static nint __RegisterXboxAchievementUpdatedCallback_NativeFunctionPtr;

	private static nint __RegisterXboxAchievementsCallback_NativeFunctionPtr;

	private static nint __RegisterForXboxGameInviteEventWithCallback_NativeFunctionPtr;

	private static nint __RegisterForXboxGameInviteEvent_NativeFunctionPtr;

	private static nint __InitXboxMultiplayerManager_NativeFunctionPtr;

	private static nint __GetXboxUserPurchaseIdAsync_NativeFunctionPtr;

	private static nint __GetXboxUserId_NativeFunctionPtr;

	private static nint __GetXboxUserCollectionsIdAsync_NativeFunctionPtr;

	private static nint __GetXboxUniqueModernGamertag_NativeFunctionPtr;

	private static nint __GetXboxTokenAndSignatureAsync_NativeFunctionPtr;

	private static nint __GetXboxMultiplayerActivity_NativeFunctionPtr;

	private static nint __GetXboxModernGamertagSuffix_NativeFunctionPtr;

	private static nint __GetXboxModernGamertag_NativeFunctionPtr;

	private static nint __GetXboxGamertagForDisplay_NativeFunctionPtr;

	private static nint __GetXboxGamertagByType_NativeFunctionPtr;

	private static nint __GetXboxGamertagAllComponents_NativeFunctionPtr;

	private static nint __GetXboxDefaultUserHandle_NativeFunctionPtr;

	private static nint __GetXboxClassicGamertag_NativeFunctionPtr;

	private static nint __GetXboxAvoidListAsync_NativeFunctionPtr;

	private static nint __GetXboxAvoidList_NativeFunctionPtr;

	private static nint __GetXboxAchievementsAsync_NativeFunctionPtr;

	private static nint __GetLastXboxInviteInfo_NativeFunctionPtr;

	private static nint __FlushXboxMultiplayerActivityRecentPlayersAsync_NativeFunctionPtr;

	private static nint __DeleteXboxMultiplayerActivityAsync_NativeFunctionPtr;

	private static nint __CheckXboxPrivilege_NativeFunctionPtr;

	private static nint __CheckXboxPermissionAsync_NativeFunctionPtr;

	private static nint __CheckXboxMultiplayerPrivilege_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static bool XboxMultiplayerManagerLobbyAddLocalUser(long UserHandle)
	{
		__XboxMultiplayerManagerLobbyAddLocalUser_FunctionParams* ptr = (__XboxMultiplayerManagerLobbyAddLocalUser_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__XboxMultiplayerManagerLobbyAddLocalUser_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __XboxMultiplayerManagerLobbyAddLocalUser_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool XboxMultiplayerManagerJoinLobby(string InviteHandleId, long UserHandle)
	{
		__XboxMultiplayerManagerJoinLobby_FunctionParams* ptr = (__XboxMultiplayerManagerJoinLobby_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__XboxMultiplayerManagerJoinLobby_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->InviteHandleId, InviteHandleId);
		ptr->UserHandle = UserHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __XboxMultiplayerManagerJoinLobby_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__XboxMultiplayerManagerJoinLobby_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool XboxMultiplayerManagerJoinGameWithName(string SessionName, string SessionTemplateName, in TArray<long>? Xuids)
	{
		__XboxMultiplayerManagerJoinGameWithName_FunctionParams* ptr = (__XboxMultiplayerManagerJoinGameWithName_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__XboxMultiplayerManagerJoinGameWithName_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->SessionName, SessionName);
		FString.CopyFrom(&ptr->SessionTemplateName, SessionTemplateName);
		TArray<long>? obj = Xuids;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Xuids));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __XboxMultiplayerManagerJoinGameWithName_NativeFunctionPtr, ptr);
		Xuids?.MoveAssign((nint)(&ptr->Xuids));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__XboxMultiplayerManagerJoinGameWithName_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool XboxMultiplayerManagerJoinGameFromLobby(string SessionTemplateName)
	{
		__XboxMultiplayerManagerJoinGameFromLobby_FunctionParams* ptr = (__XboxMultiplayerManagerJoinGameFromLobby_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__XboxMultiplayerManagerJoinGameFromLobby_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->SessionTemplateName, SessionTemplateName);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __XboxMultiplayerManagerJoinGameFromLobby_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__XboxMultiplayerManagerJoinGameFromLobby_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void UpdateXboxMultiplayerActivityRecentPlayersAsync(long UserHandle, in TArray<FXboxRecentPlayerUpdate>? Updates, FOnXboxCallResult? Callback)
	{
		__UpdateXboxMultiplayerActivityRecentPlayersAsync_FunctionParams* ptr = (__UpdateXboxMultiplayerActivityRecentPlayersAsync_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateXboxMultiplayerActivityRecentPlayersAsync_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		TArray<FXboxRecentPlayerUpdate>? obj = Updates;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Updates));
		}
		FScriptDelegate.NativeCopy((nint)(&ptr->Callback), Callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UpdateXboxMultiplayerActivityRecentPlayersAsync_NativeFunctionPtr, ptr);
		Updates?.MoveAssign((nint)(&ptr->Updates));
		UnrealReflectionUtils.DestroyStruct(__UpdateXboxMultiplayerActivityRecentPlayersAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void UpdateXboxAchievementAsync(long UserHandle, long Xuid, string AchievementId, int PercentComplete)
	{
		__UpdateXboxAchievementAsync_FunctionParams* ptr = (__UpdateXboxAchievementAsync_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateXboxAchievementAsync_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		ptr->Xuid = Xuid;
		FString.CopyFrom(&ptr->AchievementId, AchievementId);
		ptr->PercentComplete = PercentComplete;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UpdateXboxAchievementAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__UpdateXboxAchievementAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void UnregisterXboxAchievementUpdatedCallback()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnregisterXboxAchievementUpdatedCallback_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void UnregisterXboxAchievementsCallback()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnregisterXboxAchievementsCallback_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void UnregisterFromXboxGameInviteEvent()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnregisterFromXboxGameInviteEvent_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static bool ShowXboxPlayerProfileCard(long LocalUserHandle, long TargetXuid)
	{
		__ShowXboxPlayerProfileCard_FunctionParams* ptr = (__ShowXboxPlayerProfileCard_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ShowXboxPlayerProfileCard_NativeFunctionPtr, ptr);
		ptr->LocalUserHandle = LocalUserHandle;
		ptr->TargetXuid = TargetXuid;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ShowXboxPlayerProfileCard_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool ShowXboxMultiplayerActivityGameInvite(long UserHandle)
	{
		__ShowXboxMultiplayerActivityGameInvite_FunctionParams* ptr = (__ShowXboxMultiplayerActivityGameInvite_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ShowXboxMultiplayerActivityGameInvite_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ShowXboxMultiplayerActivityGameInvite_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool ShowKeyBoard(bool State)
	{
		__ShowKeyBoard_FunctionParams* ptr = (__ShowKeyBoard_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ShowKeyBoard_NativeFunctionPtr, ptr);
		ptr->State = State;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ShowKeyBoard_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void SetXboxMultiplayerActivityAsync(long UserHandle, long xuid, string ConnectionString, int MaxPlayers, int CurrentPlayers, string GroupId, EXboxMultiplayerActivityJoinRestriction JoinRestriction, bool bAllowCrossPlatformJoin, FOnXboxCallResult? Callback)
	{
		__SetXboxMultiplayerActivityAsync_FunctionParams* ptr = (__SetXboxMultiplayerActivityAsync_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetXboxMultiplayerActivityAsync_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		ptr->xuid = xuid;
		FString.CopyFrom(&ptr->ConnectionString, ConnectionString);
		ptr->MaxPlayers = MaxPlayers;
		ptr->CurrentPlayers = CurrentPlayers;
		FString.CopyFrom(&ptr->GroupId, GroupId);
		ptr->JoinRestriction = JoinRestriction;
		ptr->bAllowCrossPlatformJoin = bAllowCrossPlatformJoin;
		FScriptDelegate.NativeCopy((nint)(&ptr->Callback), Callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetXboxMultiplayerActivityAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetXboxMultiplayerActivityAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool SendXboxMultiplayerActivityInvites(long UserHandle, in TArray<long>? TargetXuids, bool bCrossNetwork, string ConnectionString)
	{
		__SendXboxMultiplayerActivityInvites_FunctionParams* ptr = (__SendXboxMultiplayerActivityInvites_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SendXboxMultiplayerActivityInvites_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		TArray<long>? obj = TargetXuids;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->TargetXuids));
		}
		ptr->bCrossNetwork = bCrossNetwork;
		FString.CopyFrom(&ptr->ConnectionString, ConnectionString);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SendXboxMultiplayerActivityInvites_NativeFunctionPtr, ptr);
		TargetXuids?.MoveAssign((nint)(&ptr->TargetXuids));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SendXboxMultiplayerActivityInvites_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool ResolveXboxPrivilegeWithUi(long UserHandle, EXboxUserPrivilege Privilege, EXboxUserPrivilegeOptions Options)
	{
		__ResolveXboxPrivilegeWithUi_FunctionParams* ptr = (__ResolveXboxPrivilegeWithUi_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ResolveXboxPrivilegeWithUi_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		ptr->Privilege = Privilege;
		ptr->Options = Options;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ResolveXboxPrivilegeWithUi_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool ResolveXboxMultiplayerPrivilegeWithUi(long UserHandle)
	{
		__ResolveXboxMultiplayerPrivilegeWithUi_FunctionParams* ptr = (__ResolveXboxMultiplayerPrivilegeWithUi_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ResolveXboxMultiplayerPrivilegeWithUi_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ResolveXboxMultiplayerPrivilegeWithUi_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void RegisterXboxAchievementUpdatedCallback(FOnXboxAchievementUpdated? Callback)
	{
		__RegisterXboxAchievementUpdatedCallback_FunctionParams* ptr = (__RegisterXboxAchievementUpdatedCallback_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterXboxAchievementUpdatedCallback_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->Callback), Callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterXboxAchievementUpdatedCallback_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RegisterXboxAchievementUpdatedCallback_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RegisterXboxAchievementsCallback(FOnXboxAchievementsReceived? Callback)
	{
		__RegisterXboxAchievementsCallback_FunctionParams* ptr = (__RegisterXboxAchievementsCallback_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterXboxAchievementsCallback_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->Callback), Callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterXboxAchievementsCallback_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RegisterXboxAchievementsCallback_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool RegisterForXboxGameInviteEventWithCallback(FOnXboxInviteReceivedDynamic? Callback)
	{
		__RegisterForXboxGameInviteEventWithCallback_FunctionParams* ptr = (__RegisterForXboxGameInviteEventWithCallback_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterForXboxGameInviteEventWithCallback_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->Callback), Callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterForXboxGameInviteEventWithCallback_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__RegisterForXboxGameInviteEventWithCallback_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool RegisterForXboxGameInviteEvent()
	{
		__RegisterForXboxGameInviteEvent_FunctionParams* ptr = (__RegisterForXboxGameInviteEvent_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterForXboxGameInviteEvent_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterForXboxGameInviteEvent_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool InitXboxMultiplayerManager(string LobbySessionTemplateName)
	{
		__InitXboxMultiplayerManager_FunctionParams* ptr = (__InitXboxMultiplayerManager_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InitXboxMultiplayerManager_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->LobbySessionTemplateName, LobbySessionTemplateName);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __InitXboxMultiplayerManager_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__InitXboxMultiplayerManager_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void GetXboxUserPurchaseIdAsync(long UserHandle, string ServiceTicket, string PublisherUserId, FOnXboxUserStoreIdResult? Callback)
	{
		__GetXboxUserPurchaseIdAsync_FunctionParams* ptr = (__GetXboxUserPurchaseIdAsync_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxUserPurchaseIdAsync_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		FString.CopyFrom(&ptr->ServiceTicket, ServiceTicket);
		FString.CopyFrom(&ptr->PublisherUserId, PublisherUserId);
		FScriptDelegate.NativeCopy((nint)(&ptr->Callback), Callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxUserPurchaseIdAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__GetXboxUserPurchaseIdAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static FXboxUserIdResult GetXboxUserId(long UserHandle)
	{
		__GetXboxUserId_FunctionParams* ptr = (__GetXboxUserId_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxUserId_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxUserId_NativeFunctionPtr, ptr);
		return new FXboxUserIdResult((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe static void GetXboxUserCollectionsIdAsync(long UserHandle, string ServiceTicket, string PublisherUserId, FOnXboxUserStoreIdResult? Callback)
	{
		__GetXboxUserCollectionsIdAsync_FunctionParams* ptr = (__GetXboxUserCollectionsIdAsync_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxUserCollectionsIdAsync_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		FString.CopyFrom(&ptr->ServiceTicket, ServiceTicket);
		FString.CopyFrom(&ptr->PublisherUserId, PublisherUserId);
		FScriptDelegate.NativeCopy((nint)(&ptr->Callback), Callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxUserCollectionsIdAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__GetXboxUserCollectionsIdAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool GetXboxUniqueModernGamertag(long UserHandle, ref string OutUniqueModernGamertag)
	{
		__GetXboxUniqueModernGamertag_FunctionParams* ptr = (__GetXboxUniqueModernGamertag_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxUniqueModernGamertag_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		FString.CopyFrom(&ptr->OutUniqueModernGamertag, OutUniqueModernGamertag);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxUniqueModernGamertag_NativeFunctionPtr, ptr);
		OutUniqueModernGamertag = FString.ToString(&ptr->OutUniqueModernGamertag);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetXboxUniqueModernGamertag_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void GetXboxTokenAndSignatureAsync(long UserHandle, string Url, FOnXboxTokenAndSignatureResult? Callback)
	{
		__GetXboxTokenAndSignatureAsync_FunctionParams* ptr = (__GetXboxTokenAndSignatureAsync_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxTokenAndSignatureAsync_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		FString.CopyFrom(&ptr->Url, Url);
		FScriptDelegate.NativeCopy((nint)(&ptr->Callback), Callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxTokenAndSignatureAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__GetXboxTokenAndSignatureAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool GetXboxMultiplayerActivity(long UserHandle, long TargetXuid, ref string OutConnectionString, ref int OutMaxPlayers, ref int OutCurrentPlayers, ref string OutGroupId)
	{
		__GetXboxMultiplayerActivity_FunctionParams* ptr = (__GetXboxMultiplayerActivity_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxMultiplayerActivity_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		ptr->TargetXuid = TargetXuid;
		FString.CopyFrom(&ptr->OutConnectionString, OutConnectionString);
		ptr->OutMaxPlayers = OutMaxPlayers;
		ptr->OutCurrentPlayers = OutCurrentPlayers;
		FString.CopyFrom(&ptr->OutGroupId, OutGroupId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxMultiplayerActivity_NativeFunctionPtr, ptr);
		OutConnectionString = FString.ToString(&ptr->OutConnectionString);
		OutMaxPlayers = ptr->OutMaxPlayers;
		OutCurrentPlayers = ptr->OutCurrentPlayers;
		OutGroupId = FString.ToString(&ptr->OutGroupId);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetXboxMultiplayerActivity_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetXboxModernGamertagSuffix(long UserHandle, ref string OutSuffix)
	{
		__GetXboxModernGamertagSuffix_FunctionParams* ptr = (__GetXboxModernGamertagSuffix_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxModernGamertagSuffix_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		FString.CopyFrom(&ptr->OutSuffix, OutSuffix);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxModernGamertagSuffix_NativeFunctionPtr, ptr);
		OutSuffix = FString.ToString(&ptr->OutSuffix);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetXboxModernGamertagSuffix_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetXboxModernGamertag(long UserHandle, ref string OutGamertag)
	{
		__GetXboxModernGamertag_FunctionParams* ptr = (__GetXboxModernGamertag_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxModernGamertag_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		FString.CopyFrom(&ptr->OutGamertag, OutGamertag);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxModernGamertag_NativeFunctionPtr, ptr);
		OutGamertag = FString.ToString(&ptr->OutGamertag);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetXboxModernGamertag_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static FXboxGamertagResult GetXboxGamertagForDisplay(long UserHandle, EXboxGamertagComponent Component)
	{
		__GetXboxGamertagForDisplay_FunctionParams* ptr = (__GetXboxGamertagForDisplay_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxGamertagForDisplay_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		ptr->Component = Component;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxGamertagForDisplay_NativeFunctionPtr, ptr);
		FXboxGamertagResult result = new FXboxGamertagResult((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetXboxGamertagForDisplay_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetXboxGamertagByType(long UserHandle, EXboxGamertagComponent Component, ref string OutGamertag)
	{
		__GetXboxGamertagByType_FunctionParams* ptr = (__GetXboxGamertagByType_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxGamertagByType_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		ptr->Component = Component;
		FString.CopyFrom(&ptr->OutGamertag, OutGamertag);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxGamertagByType_NativeFunctionPtr, ptr);
		OutGamertag = FString.ToString(&ptr->OutGamertag);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetXboxGamertagByType_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetXboxGamertagAllComponents(long UserHandle, ref string OutModernGamertag, ref string OutSuffix, ref string OutUniqueModernGamertag, ref string OutClassicGamertag)
	{
		__GetXboxGamertagAllComponents_FunctionParams* ptr = (__GetXboxGamertagAllComponents_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxGamertagAllComponents_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		FString.CopyFrom(&ptr->OutModernGamertag, OutModernGamertag);
		FString.CopyFrom(&ptr->OutSuffix, OutSuffix);
		FString.CopyFrom(&ptr->OutUniqueModernGamertag, OutUniqueModernGamertag);
		FString.CopyFrom(&ptr->OutClassicGamertag, OutClassicGamertag);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxGamertagAllComponents_NativeFunctionPtr, ptr);
		OutModernGamertag = FString.ToString(&ptr->OutModernGamertag);
		OutSuffix = FString.ToString(&ptr->OutSuffix);
		OutUniqueModernGamertag = FString.ToString(&ptr->OutUniqueModernGamertag);
		OutClassicGamertag = FString.ToString(&ptr->OutClassicGamertag);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetXboxGamertagAllComponents_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetXboxDefaultUserHandle(ref long OutUserHandle)
	{
		__GetXboxDefaultUserHandle_FunctionParams* ptr = (__GetXboxDefaultUserHandle_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxDefaultUserHandle_NativeFunctionPtr, ptr);
		ptr->OutUserHandle = OutUserHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxDefaultUserHandle_NativeFunctionPtr, ptr);
		OutUserHandle = ptr->OutUserHandle;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetXboxClassicGamertag(long UserHandle, ref string OutGamertag)
	{
		__GetXboxClassicGamertag_FunctionParams* ptr = (__GetXboxClassicGamertag_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxClassicGamertag_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		FString.CopyFrom(&ptr->OutGamertag, OutGamertag);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxClassicGamertag_NativeFunctionPtr, ptr);
		OutGamertag = FString.ToString(&ptr->OutGamertag);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetXboxClassicGamertag_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void GetXboxAvoidListAsync(long UserHandle, FOnXboxAvoidListResult? Callback)
	{
		__GetXboxAvoidListAsync_FunctionParams* ptr = (__GetXboxAvoidListAsync_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxAvoidListAsync_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		FScriptDelegate.NativeCopy((nint)(&ptr->Callback), Callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxAvoidListAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__GetXboxAvoidListAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static FXboxAvoidListResult GetXboxAvoidList(long UserHandle)
	{
		__GetXboxAvoidList_FunctionParams* ptr = (__GetXboxAvoidList_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxAvoidList_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxAvoidList_NativeFunctionPtr, ptr);
		FXboxAvoidListResult result = new FXboxAvoidListResult((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetXboxAvoidList_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void GetXboxAchievementsAsync(long UserHandle, long Xuid, EXboxAchievementType AchievementType, bool bUnlockedOnly, EXboxAchievementOrderBy OrderBy, int SkipItems, int MaxItems)
	{
		__GetXboxAchievementsAsync_FunctionParams* ptr = (__GetXboxAchievementsAsync_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetXboxAchievementsAsync_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		ptr->Xuid = Xuid;
		ptr->AchievementType = AchievementType;
		ptr->bUnlockedOnly = bUnlockedOnly;
		ptr->OrderBy = OrderBy;
		ptr->SkipItems = SkipItems;
		ptr->MaxItems = MaxItems;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetXboxAchievementsAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static FXboxInviteInfo GetLastXboxInviteInfo()
	{
		__GetLastXboxInviteInfo_FunctionParams* ptr = (__GetLastXboxInviteInfo_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetLastXboxInviteInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetLastXboxInviteInfo_NativeFunctionPtr, ptr);
		FXboxInviteInfo result = new FXboxInviteInfo((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetLastXboxInviteInfo_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void FlushXboxMultiplayerActivityRecentPlayersAsync(long UserHandle)
	{
		__FlushXboxMultiplayerActivityRecentPlayersAsync_FunctionParams* ptr = (__FlushXboxMultiplayerActivityRecentPlayersAsync_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__FlushXboxMultiplayerActivityRecentPlayersAsync_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __FlushXboxMultiplayerActivityRecentPlayersAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void DeleteXboxMultiplayerActivityAsync(long UserHandle, FOnXboxCallResult? Callback)
	{
		__DeleteXboxMultiplayerActivityAsync_FunctionParams* ptr = (__DeleteXboxMultiplayerActivityAsync_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DeleteXboxMultiplayerActivityAsync_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		FScriptDelegate.NativeCopy((nint)(&ptr->Callback), Callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DeleteXboxMultiplayerActivityAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__DeleteXboxMultiplayerActivityAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static FXboxMultiplayerPrivilegeResult CheckXboxPrivilege(long UserHandle, EXboxUserPrivilege Privilege, EXboxUserPrivilegeOptions Options)
	{
		__CheckXboxPrivilege_FunctionParams* ptr = (__CheckXboxPrivilege_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CheckXboxPrivilege_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		ptr->Privilege = Privilege;
		ptr->Options = Options;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CheckXboxPrivilege_NativeFunctionPtr, ptr);
		return new FXboxMultiplayerPrivilegeResult((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe static void CheckXboxPermissionAsync(long UserHandle, long TargetXuid, EXboxPermission Permission, FOnXboxPermissionCheckResult? Callback)
	{
		__CheckXboxPermissionAsync_FunctionParams* ptr = (__CheckXboxPermissionAsync_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CheckXboxPermissionAsync_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		ptr->TargetXuid = TargetXuid;
		ptr->Permission = Permission;
		FScriptDelegate.NativeCopy((nint)(&ptr->Callback), Callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CheckXboxPermissionAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__CheckXboxPermissionAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static FXboxMultiplayerPrivilegeResult CheckXboxMultiplayerPrivilege(long UserHandle)
	{
		__CheckXboxMultiplayerPrivilege_FunctionParams* ptr = (__CheckXboxMultiplayerPrivilege_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CheckXboxMultiplayerPrivilege_NativeFunctionPtr, ptr);
		ptr->UserHandle = UserHandle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CheckXboxMultiplayerPrivilege_NativeFunctionPtr, ptr);
		return new FXboxMultiplayerPrivilegeResult((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	static UKuroStaticXSXLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroStaticXSXLibrary");
	}

	protected UKuroStaticXSXLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
