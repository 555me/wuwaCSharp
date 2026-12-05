using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroStaticPS5Library")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroStaticPS5Library : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __UpdateTrophyProgressWithContextIdAndHandleIdAsync_FunctionParams
	{
		[FieldOffset(0)]
		public int context;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public int trophyId;

		[FieldOffset(12)]
		public int progress;

		[FieldOffset(16)]
		public byte callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __UpdateTrophyProgressWithContextIdAndHandleId_FunctionParams
	{
		[FieldOffset(0)]
		public int context;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public int trophyId;

		[FieldOffset(12)]
		public int progress;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __UpdateTrophyProgress_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public int trophyId;

		[FieldOffset(20)]
		public int progress;

		[FieldOffset(24)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __UnlockTrophyWithContextIdAndHandleIdAsync_FunctionParams
	{
		[FieldOffset(0)]
		public int contextId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public int trophyId;

		[FieldOffset(16)]
		public byte callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __UnlockTrophyWithContextIdAndHandleId_FunctionParams
	{
		[FieldOffset(0)]
		public int contextId;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public int trophyId;

		[FieldOffset(12)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UnlockTrophy_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public int trophyId;

		[FieldOffset(20)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __UdsEventPropertyObjectSetUInt64_FunctionParams
	{
		[FieldOffset(0)]
		public long proPtr;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public long value;

		[FieldOffset(32)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __UdsEventPropertyObjectSetUInt32_FunctionParams
	{
		[FieldOffset(0)]
		public long proPtr;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public int value;

		[FieldOffset(28)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __UdsEventPropertyObjectSetString_FunctionParams
	{
		[FieldOffset(0)]
		public long proPtr;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public FString value;

		[FieldOffset(40)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __UdsEventPropertyObjectSetInt64_FunctionParams
	{
		[FieldOffset(0)]
		public long proPtr;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public long value;

		[FieldOffset(32)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __UdsEventPropertyObjectSetInt32_FunctionParams
	{
		[FieldOffset(0)]
		public long proPtr;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public int value;

		[FieldOffset(28)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __UdsEventPropertyObjectSetFloat64_FunctionParams
	{
		[FieldOffset(0)]
		public long proPtr;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public double value;

		[FieldOffset(32)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __UdsEventPropertyObjectSetFloat32_FunctionParams
	{
		[FieldOffset(0)]
		public long proPtr;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public float value;

		[FieldOffset(28)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __UdsEventPropertyObjectSetBool_FunctionParams
	{
		[FieldOffset(0)]
		public long proPtr;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public bool value;

		[FieldOffset(28)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __UdsEventPropertyArraySetString_FunctionParams
	{
		[FieldOffset(0)]
		public long proPtr;

		[FieldOffset(8)]
		public FString key;

		[FieldOffset(24)]
		public byte value;

		[FieldOffset(40)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __TerminateWebBrowser_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ShowPsStoreIcon_FunctionParams
	{
		[FieldOffset(0)]
		public int position;

		[FieldOffset(4)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetPlayerSessionJoinableUserType_FunctionParams
	{
		[FieldOffset(0)]
		public int joinableUserType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SceNpGetNpReachabilityState_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public int outState;

		[FieldOffset(20)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RemoveCacheElement_FunctionParams
	{
		[FieldOffset(0)]
		public FString key;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __RegisterUdsContext_FunctionParams
	{
		[FieldOffset(0)]
		public int context;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __RegisterTrophyContextAsync_FunctionParams
	{
		[FieldOffset(0)]
		public int context;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public FString optionsLong;

		[FieldOffset(24)]
		public byte callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __PostUdsEvent_FunctionParams
	{
		[FieldOffset(0)]
		public int context;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public long eventPtr;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __PollWebBrowser_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __PollCheckoutDialogResult_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __OpenWebView_FunctionParams
	{
		[FieldOffset(0)]
		public FString Url;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OpenWebBrowser_FunctionParams
	{
		[FieldOffset(0)]
		public FString Url;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __OpenMessageDialog_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public int openMode;

		[FieldOffset(20)]
		public int msgType;

		[FieldOffset(24)]
		public byte callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __OpenCheckoutDialog_FunctionParams
	{
		[FieldOffset(0)]
		public FString ProductLabel;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __NotifyPremiumFeature_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public bool isPlayStationOnly;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __NotifyPremium_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __JoinPlayerSession_FunctionParams
	{
		[FieldOffset(0)]
		public FString playerSessionId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __InitWebApi_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __InitNpUniversalDataSystem_FunctionParams
	{
		[FieldOffset(0)]
		public int poolSize;

		[FieldOffset(4)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __HidePsStoreIcon_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetUserIdByAccountId_FunctionParams
	{
		[FieldOffset(0)]
		public FString accountId;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetUserId_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __GetTrophyListWithContextIdAndHandleIdAsync_FunctionParams
	{
		[FieldOffset(0)]
		public int inputOffset;

		[FieldOffset(4)]
		public int length;

		[FieldOffset(8)]
		public int context;

		[FieldOffset(12)]
		public int handle;

		[FieldOffset(16)]
		public byte callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __GetTrophyListWithContextIdAndHandleId_FunctionParams
	{
		[FieldOffset(0)]
		public int context;

		[FieldOffset(4)]
		public int handle;

		[FieldOffset(8)]
		public int inputOffset;

		[FieldOffset(12)]
		public int length;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __GetTrophyList_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public int inputOffset;

		[FieldOffset(20)]
		public int length;

		[FieldOffset(24)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetStoreProductsWithParams_FunctionParams
	{
		[FieldOffset(0)]
		public int ServiceLabel;

		[FieldOffset(4)]
		public int Offset;

		[FieldOffset(8)]
		public int Limit;

		[FieldOffset(16)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetStoreProducts_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetPlayerIdByPlayerSessionId_FunctionParams
	{
		[FieldOffset(0)]
		public FString playerSessionId;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetOnlineIdByUserId_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetMessageDialogStateAsync_FunctionParams
	{
		[FieldOffset(0)]
		public byte callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __GetIdToken_FunctionParams
	{
		[FieldOffset(0)]
		public FString ClientId;

		[FieldOffset(16)]
		public FString ClientSecret;

		[FieldOffset(32)]
		public FString Scope;

		[FieldOffset(48)]
		public FString IdToken;

		[FieldOffset(64)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetCountryCodeByUserId_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __GetCommunicationRestrictionStatusAsync_FunctionParams
	{
		[FieldOffset(0)]
		public FString accountId;

		[FieldOffset(16)]
		public byte callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetCacheMapElement_FunctionParams
	{
		[FieldOffset(0)]
		public FString key;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetBlockUserListAsync_FunctionParams
	{
		[FieldOffset(0)]
		public int offset;

		[FieldOffset(4)]
		public int limit;

		[FieldOffset(8)]
		public byte Delegate;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetBlockUserList_FunctionParams
	{
		[FieldOffset(0)]
		public int offset;

		[FieldOffset(4)]
		public int limit;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __GetAuthCode_FunctionParams
	{
		[FieldOffset(0)]
		public FString ClientId;

		[FieldOffset(16)]
		public FString Scope;

		[FieldOffset(32)]
		public FString AuthCode;

		[FieldOffset(48)]
		public int IssuerId;

		[FieldOffset(52)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __GetAccountIdByUserId_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __DestroyUdsHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(4)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __DestroyUdsEvent_FunctionParams
	{
		[FieldOffset(0)]
		public long eventPtr;

		[FieldOffset(8)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __DestroyUdsContext_FunctionParams
	{
		[FieldOffset(0)]
		public int context;

		[FieldOffset(4)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __DestroyTrophyHandleAsync_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public byte callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __DestroyTrophyContextAsync_FunctionParams
	{
		[FieldOffset(0)]
		public int context;

		[FieldOffset(8)]
		public byte callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __CreateUdsHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(4)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __CreateUdsEvent_FunctionParams
	{
		[FieldOffset(0)]
		public FString eventName;

		[FieldOffset(16)]
		public long outEventPtr;

		[FieldOffset(24)]
		public long outProPtr;

		[FieldOffset(32)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CreateUdsContext_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public int context;

		[FieldOffset(20)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __CreateTrophyHandleAsync_FunctionParams
	{
		[FieldOffset(0)]
		public byte callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __CreateTrophyContextAsync_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public int serviceLabel;

		[FieldOffset(24)]
		public FString optionsLong;

		[FieldOffset(40)]
		public byte callback;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __CreatePlayerSession_FunctionParams
	{
		[FieldOffset(0)]
		public int joinableUserType;

		[FieldOffset(8)]
		public FString playerId;

		[FieldOffset(24)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __CloseWebBrowser_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __CheckUserPremium_FunctionParams
	{
		[FieldOffset(0)]
		public FString userId;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __CheckJoinSession_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AddJoinSessionDelegate_FunctionParams
	{
		[FieldOffset(0)]
		public byte InDelegate;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __AddCacheMapElement_FunctionParams
	{
		[FieldOffset(0)]
		public FString key;

		[FieldOffset(16)]
		public FString value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __AbortUdsHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(4)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __AbortTrophyHandleAsync_FunctionParams
	{
		[FieldOffset(0)]
		public int handle;

		[FieldOffset(8)]
		public byte callback;
	}

	public new const string __ObjectPath = "/Script/KuroUtility.KuroStaticPS5Library";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __UpdateTrophyProgressWithContextIdAndHandleIdAsync_NativeFunctionPtr;

	private static nint __UpdateTrophyProgressWithContextIdAndHandleId_NativeFunctionPtr;

	private static nint __UpdateTrophyProgress_NativeFunctionPtr;

	private static nint __UnlockTrophyWithContextIdAndHandleIdAsync_NativeFunctionPtr;

	private static nint __UnlockTrophyWithContextIdAndHandleId_NativeFunctionPtr;

	private static nint __UnlockTrophy_NativeFunctionPtr;

	private static nint __UdsEventPropertyObjectSetUInt64_NativeFunctionPtr;

	private static nint __UdsEventPropertyObjectSetUInt32_NativeFunctionPtr;

	private static nint __UdsEventPropertyObjectSetString_NativeFunctionPtr;

	private static nint __UdsEventPropertyObjectSetInt64_NativeFunctionPtr;

	private static nint __UdsEventPropertyObjectSetInt32_NativeFunctionPtr;

	private static nint __UdsEventPropertyObjectSetFloat64_NativeFunctionPtr;

	private static nint __UdsEventPropertyObjectSetFloat32_NativeFunctionPtr;

	private static nint __UdsEventPropertyObjectSetBool_NativeFunctionPtr;

	private static nint __UdsEventPropertyArraySetString_NativeFunctionPtr;

	private static nint __TerminateWebBrowser_NativeFunctionPtr;

	private static nint __TerminateMessageDialog_NativeFunctionPtr;

	private static nint __ShowPsStoreIcon_NativeFunctionPtr;

	private static nint __SetPlayerSessionJoinableUserType_NativeFunctionPtr;

	private static nint __SceNpGetNpReachabilityState_NativeFunctionPtr;

	private static nint __RemoveCacheElement_NativeFunctionPtr;

	private static nint __RegisterUdsContext_NativeFunctionPtr;

	private static nint __RegisterTrophyContextAsync_NativeFunctionPtr;

	private static nint __PostUdsEvent_NativeFunctionPtr;

	private static nint __PollWebBrowser_NativeFunctionPtr;

	private static nint __PollCheckoutDialogResult_NativeFunctionPtr;

	private static nint __OpenWebView_NativeFunctionPtr;

	private static nint __OpenWebBrowser_NativeFunctionPtr;

	private static nint __OpenMessageDialog_NativeFunctionPtr;

	private static nint __OpenCheckoutDialog_NativeFunctionPtr;

	private static nint __NotifyPremiumFeature_NativeFunctionPtr;

	private static nint __NotifyPremium_NativeFunctionPtr;

	private static nint __LeavePlayerSession_NativeFunctionPtr;

	private static nint __JoinPlayerSession_NativeFunctionPtr;

	private static nint __InitWebApi_NativeFunctionPtr;

	private static nint __InitNpUniversalDataSystem_NativeFunctionPtr;

	private static nint __HidePsStoreIcon_NativeFunctionPtr;

	private static nint __GetUserIdByAccountId_NativeFunctionPtr;

	private static nint __GetUserId_NativeFunctionPtr;

	private static nint __GetTrophyListWithContextIdAndHandleIdAsync_NativeFunctionPtr;

	private static nint __GetTrophyListWithContextIdAndHandleId_NativeFunctionPtr;

	private static nint __GetTrophyList_NativeFunctionPtr;

	private static nint __GetStoreProductsWithParams_NativeFunctionPtr;

	private static nint __GetStoreProducts_NativeFunctionPtr;

	private static nint __GetPlayerIdByPlayerSessionId_NativeFunctionPtr;

	private static nint __GetOnlineIdByUserId_NativeFunctionPtr;

	private static nint __GetMessageDialogStateAsync_NativeFunctionPtr;

	private static nint __GetIdToken_NativeFunctionPtr;

	private static nint __GetCountryCodeByUserId_NativeFunctionPtr;

	private static nint __GetCommunicationRestrictionStatusAsync_NativeFunctionPtr;

	private static nint __GetCacheMapElement_NativeFunctionPtr;

	private static nint __GetBlockUserListAsync_NativeFunctionPtr;

	private static nint __GetBlockUserList_NativeFunctionPtr;

	private static nint __GetAuthCode_NativeFunctionPtr;

	private static nint __GetAccountIdByUserId_NativeFunctionPtr;

	private static nint __DestroyUdsHandle_NativeFunctionPtr;

	private static nint __DestroyUdsEvent_NativeFunctionPtr;

	private static nint __DestroyUdsContext_NativeFunctionPtr;

	private static nint __DestroyTrophyHandleAsync_NativeFunctionPtr;

	private static nint __DestroyTrophyContextAsync_NativeFunctionPtr;

	private static nint __CreateUdsHandle_NativeFunctionPtr;

	private static nint __CreateUdsEvent_NativeFunctionPtr;

	private static nint __CreateUdsContext_NativeFunctionPtr;

	private static nint __CreateTrophyHandleAsync_NativeFunctionPtr;

	private static nint __CreateTrophyContextAsync_NativeFunctionPtr;

	private static nint __CreatePlayerSession_NativeFunctionPtr;

	private static nint __CloseWebBrowser_NativeFunctionPtr;

	private static nint __ClearJoinSessionHandle_NativeFunctionPtr;

	private static nint __ClearJoinSessionDelegate_NativeFunctionPtr;

	private static nint __CheckUserPremium_NativeFunctionPtr;

	private static nint __CheckJoinSession_NativeFunctionPtr;

	private static nint __AddJoinSessionDelegate_NativeFunctionPtr;

	private static nint __AddCacheMapElement_NativeFunctionPtr;

	private static nint __AbortUdsHandle_NativeFunctionPtr;

	private static nint __AbortTrophyHandleAsync_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroStaticPS5Library()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroStaticPS5Library(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void UpdateTrophyProgressWithContextIdAndHandleIdAsync(int context, int handle, int trophyId, int progress, in FPlayStationUpdateTrophyCallBack? callback)
	{
		__UpdateTrophyProgressWithContextIdAndHandleIdAsync_FunctionParams* ptr = (__UpdateTrophyProgressWithContextIdAndHandleIdAsync_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateTrophyProgressWithContextIdAndHandleIdAsync_NativeFunctionPtr, ptr);
		ptr->context = context;
		ptr->handle = handle;
		ptr->trophyId = trophyId;
		ptr->progress = progress;
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UpdateTrophyProgressWithContextIdAndHandleIdAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__UpdateTrophyProgressWithContextIdAndHandleIdAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int UpdateTrophyProgressWithContextIdAndHandleId(int context, int handle, int trophyId, int progress)
	{
		__UpdateTrophyProgressWithContextIdAndHandleId_FunctionParams* ptr = (__UpdateTrophyProgressWithContextIdAndHandleId_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateTrophyProgressWithContextIdAndHandleId_NativeFunctionPtr, ptr);
		ptr->context = context;
		ptr->handle = handle;
		ptr->trophyId = trophyId;
		ptr->progress = progress;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UpdateTrophyProgressWithContextIdAndHandleId_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int UpdateTrophyProgress(ref string userId, int trophyId, int progress)
	{
		__UpdateTrophyProgress_FunctionParams* ptr = (__UpdateTrophyProgress_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateTrophyProgress_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		ptr->trophyId = trophyId;
		ptr->progress = progress;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UpdateTrophyProgress_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__UpdateTrophyProgress_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void UnlockTrophyWithContextIdAndHandleIdAsync(int contextId, int handle, int trophyId, in FPlayStationUnlockTrophyCallBack? callback)
	{
		__UnlockTrophyWithContextIdAndHandleIdAsync_FunctionParams* ptr = (__UnlockTrophyWithContextIdAndHandleIdAsync_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UnlockTrophyWithContextIdAndHandleIdAsync_NativeFunctionPtr, ptr);
		ptr->contextId = contextId;
		ptr->handle = handle;
		ptr->trophyId = trophyId;
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnlockTrophyWithContextIdAndHandleIdAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__UnlockTrophyWithContextIdAndHandleIdAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int UnlockTrophyWithContextIdAndHandleId(int contextId, int handle, int trophyId)
	{
		__UnlockTrophyWithContextIdAndHandleId_FunctionParams* ptr = (__UnlockTrophyWithContextIdAndHandleId_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UnlockTrophyWithContextIdAndHandleId_NativeFunctionPtr, ptr);
		ptr->contextId = contextId;
		ptr->handle = handle;
		ptr->trophyId = trophyId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnlockTrophyWithContextIdAndHandleId_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int UnlockTrophy(ref string userId, int trophyId)
	{
		__UnlockTrophy_FunctionParams* ptr = (__UnlockTrophy_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UnlockTrophy_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		ptr->trophyId = trophyId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnlockTrophy_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__UnlockTrophy_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int UdsEventPropertyObjectSetUInt64(long proPtr, ref string key, long value)
	{
		__UdsEventPropertyObjectSetUInt64_FunctionParams* ptr = (__UdsEventPropertyObjectSetUInt64_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UdsEventPropertyObjectSetUInt64_NativeFunctionPtr, ptr);
		ptr->proPtr = proPtr;
		FString.CopyFrom(&ptr->key, key);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UdsEventPropertyObjectSetUInt64_NativeFunctionPtr, ptr);
		key = FString.ToString(&ptr->key);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__UdsEventPropertyObjectSetUInt64_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int UdsEventPropertyObjectSetUInt32(long proPtr, ref string key, int value)
	{
		__UdsEventPropertyObjectSetUInt32_FunctionParams* ptr = (__UdsEventPropertyObjectSetUInt32_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UdsEventPropertyObjectSetUInt32_NativeFunctionPtr, ptr);
		ptr->proPtr = proPtr;
		FString.CopyFrom(&ptr->key, key);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UdsEventPropertyObjectSetUInt32_NativeFunctionPtr, ptr);
		key = FString.ToString(&ptr->key);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__UdsEventPropertyObjectSetUInt32_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int UdsEventPropertyObjectSetString(long proPtr, ref string key, ref string value)
	{
		__UdsEventPropertyObjectSetString_FunctionParams* ptr = (__UdsEventPropertyObjectSetString_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UdsEventPropertyObjectSetString_NativeFunctionPtr, ptr);
		ptr->proPtr = proPtr;
		FString.CopyFrom(&ptr->key, key);
		FString.CopyFrom(&ptr->value, value);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UdsEventPropertyObjectSetString_NativeFunctionPtr, ptr);
		key = FString.ToString(&ptr->key);
		value = FString.ToString(&ptr->value);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__UdsEventPropertyObjectSetString_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int UdsEventPropertyObjectSetInt64(long proPtr, ref string key, long value)
	{
		__UdsEventPropertyObjectSetInt64_FunctionParams* ptr = (__UdsEventPropertyObjectSetInt64_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UdsEventPropertyObjectSetInt64_NativeFunctionPtr, ptr);
		ptr->proPtr = proPtr;
		FString.CopyFrom(&ptr->key, key);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UdsEventPropertyObjectSetInt64_NativeFunctionPtr, ptr);
		key = FString.ToString(&ptr->key);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__UdsEventPropertyObjectSetInt64_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int UdsEventPropertyObjectSetInt32(long proPtr, ref string key, int value)
	{
		__UdsEventPropertyObjectSetInt32_FunctionParams* ptr = (__UdsEventPropertyObjectSetInt32_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UdsEventPropertyObjectSetInt32_NativeFunctionPtr, ptr);
		ptr->proPtr = proPtr;
		FString.CopyFrom(&ptr->key, key);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UdsEventPropertyObjectSetInt32_NativeFunctionPtr, ptr);
		key = FString.ToString(&ptr->key);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__UdsEventPropertyObjectSetInt32_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int UdsEventPropertyObjectSetFloat64(long proPtr, ref string key, double value)
	{
		__UdsEventPropertyObjectSetFloat64_FunctionParams* ptr = (__UdsEventPropertyObjectSetFloat64_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UdsEventPropertyObjectSetFloat64_NativeFunctionPtr, ptr);
		ptr->proPtr = proPtr;
		FString.CopyFrom(&ptr->key, key);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UdsEventPropertyObjectSetFloat64_NativeFunctionPtr, ptr);
		key = FString.ToString(&ptr->key);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__UdsEventPropertyObjectSetFloat64_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int UdsEventPropertyObjectSetFloat32(long proPtr, ref string key, float value)
	{
		__UdsEventPropertyObjectSetFloat32_FunctionParams* ptr = (__UdsEventPropertyObjectSetFloat32_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UdsEventPropertyObjectSetFloat32_NativeFunctionPtr, ptr);
		ptr->proPtr = proPtr;
		FString.CopyFrom(&ptr->key, key);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UdsEventPropertyObjectSetFloat32_NativeFunctionPtr, ptr);
		key = FString.ToString(&ptr->key);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__UdsEventPropertyObjectSetFloat32_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int UdsEventPropertyObjectSetBool(long proPtr, ref string key, bool value)
	{
		__UdsEventPropertyObjectSetBool_FunctionParams* ptr = (__UdsEventPropertyObjectSetBool_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UdsEventPropertyObjectSetBool_NativeFunctionPtr, ptr);
		ptr->proPtr = proPtr;
		FString.CopyFrom(&ptr->key, key);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UdsEventPropertyObjectSetBool_NativeFunctionPtr, ptr);
		key = FString.ToString(&ptr->key);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__UdsEventPropertyObjectSetBool_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int UdsEventPropertyArraySetString(long proPtr, ref string key, ref TArray<string>? value)
	{
		__UdsEventPropertyArraySetString_FunctionParams* ptr = (__UdsEventPropertyArraySetString_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UdsEventPropertyArraySetString_NativeFunctionPtr, ptr);
		ptr->proPtr = proPtr;
		FString.CopyFrom(&ptr->key, key);
		TArray<string>? obj = value;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->value));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UdsEventPropertyArraySetString_NativeFunctionPtr, ptr);
		key = FString.ToString(&ptr->key);
		value?.MoveAssign((nint)(&ptr->value));
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__UdsEventPropertyArraySetString_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int TerminateWebBrowser()
	{
		__TerminateWebBrowser_FunctionParams* ptr = (__TerminateWebBrowser_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TerminateWebBrowser_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TerminateWebBrowser_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void TerminateMessageDialog()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TerminateMessageDialog_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static int ShowPsStoreIcon(int position)
	{
		__ShowPsStoreIcon_FunctionParams* ptr = (__ShowPsStoreIcon_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ShowPsStoreIcon_NativeFunctionPtr, ptr);
		ptr->position = position;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ShowPsStoreIcon_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void SetPlayerSessionJoinableUserType(int joinableUserType)
	{
		__SetPlayerSessionJoinableUserType_FunctionParams* ptr = (__SetPlayerSessionJoinableUserType_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetPlayerSessionJoinableUserType_NativeFunctionPtr, ptr);
		ptr->joinableUserType = joinableUserType;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetPlayerSessionJoinableUserType_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int SceNpGetNpReachabilityState(ref string userId, ref int outState)
	{
		__SceNpGetNpReachabilityState_FunctionParams* ptr = (__SceNpGetNpReachabilityState_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SceNpGetNpReachabilityState_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		ptr->outState = outState;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SceNpGetNpReachabilityState_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		outState = ptr->outState;
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SceNpGetNpReachabilityState_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void RemoveCacheElement(string key)
	{
		__RemoveCacheElement_FunctionParams* ptr = (__RemoveCacheElement_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RemoveCacheElement_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->key, key);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RemoveCacheElement_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__RemoveCacheElement_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int RegisterUdsContext(int context, int handle)
	{
		__RegisterUdsContext_FunctionParams* ptr = (__RegisterUdsContext_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterUdsContext_NativeFunctionPtr, ptr);
		ptr->context = context;
		ptr->handle = handle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterUdsContext_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void RegisterTrophyContextAsync(ref int context, ref int handle, string optionsLong, in FPlayStationRegisterContextCallBack? callback)
	{
		__RegisterTrophyContextAsync_FunctionParams* ptr = (__RegisterTrophyContextAsync_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterTrophyContextAsync_NativeFunctionPtr, ptr);
		ptr->context = context;
		ptr->handle = handle;
		FString.CopyFrom(&ptr->optionsLong, optionsLong);
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterTrophyContextAsync_NativeFunctionPtr, ptr);
		context = ptr->context;
		handle = ptr->handle;
		UnrealReflectionUtils.DestroyStruct(__RegisterTrophyContextAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int PostUdsEvent(int context, int handle, long eventPtr)
	{
		__PostUdsEvent_FunctionParams* ptr = (__PostUdsEvent_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PostUdsEvent_NativeFunctionPtr, ptr);
		ptr->context = context;
		ptr->handle = handle;
		ptr->eventPtr = eventPtr;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PostUdsEvent_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool PollWebBrowser()
	{
		__PollWebBrowser_FunctionParams* ptr = (__PollWebBrowser_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PollWebBrowser_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PollWebBrowser_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int PollCheckoutDialogResult()
	{
		__PollCheckoutDialogResult_FunctionParams* ptr = (__PollCheckoutDialogResult_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PollCheckoutDialogResult_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PollCheckoutDialogResult_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int OpenWebView(ref string Url)
	{
		__OpenWebView_FunctionParams* ptr = (__OpenWebView_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OpenWebView_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Url, Url);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenWebView_NativeFunctionPtr, ptr);
		Url = FString.ToString(&ptr->Url);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__OpenWebView_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void OpenWebBrowser(ref string Url)
	{
		__OpenWebBrowser_FunctionParams* ptr = (__OpenWebBrowser_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OpenWebBrowser_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Url, Url);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenWebBrowser_NativeFunctionPtr, ptr);
		Url = FString.ToString(&ptr->Url);
		UnrealReflectionUtils.DestroyStruct(__OpenWebBrowser_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void OpenMessageDialog(ref string userId, int openMode, int msgType, in FPlayStationOpenDialogCallBack? callback)
	{
		__OpenMessageDialog_FunctionParams* ptr = (__OpenMessageDialog_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OpenMessageDialog_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		ptr->openMode = openMode;
		ptr->msgType = msgType;
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenMessageDialog_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		UnrealReflectionUtils.DestroyStruct(__OpenMessageDialog_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int OpenCheckoutDialog(ref string ProductLabel)
	{
		__OpenCheckoutDialog_FunctionParams* ptr = (__OpenCheckoutDialog_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OpenCheckoutDialog_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->ProductLabel, ProductLabel);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenCheckoutDialog_NativeFunctionPtr, ptr);
		ProductLabel = FString.ToString(&ptr->ProductLabel);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__OpenCheckoutDialog_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void NotifyPremiumFeature(ref string userId, bool isPlayStationOnly)
	{
		__NotifyPremiumFeature_FunctionParams* ptr = (__NotifyPremiumFeature_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__NotifyPremiumFeature_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		ptr->isPlayStationOnly = isPlayStationOnly;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __NotifyPremiumFeature_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		UnrealReflectionUtils.DestroyStruct(__NotifyPremiumFeature_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void NotifyPremium(ref string userId)
	{
		__NotifyPremium_FunctionParams* ptr = (__NotifyPremium_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__NotifyPremium_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __NotifyPremium_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		UnrealReflectionUtils.DestroyStruct(__NotifyPremium_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void LeavePlayerSession()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __LeavePlayerSession_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void JoinPlayerSession(ref string playerSessionId)
	{
		__JoinPlayerSession_FunctionParams* ptr = (__JoinPlayerSession_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__JoinPlayerSession_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->playerSessionId, playerSessionId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __JoinPlayerSession_NativeFunctionPtr, ptr);
		playerSessionId = FString.ToString(&ptr->playerSessionId);
		UnrealReflectionUtils.DestroyStruct(__JoinPlayerSession_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int InitWebApi(ref string userId)
	{
		__InitWebApi_FunctionParams* ptr = (__InitWebApi_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InitWebApi_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __InitWebApi_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__InitWebApi_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int InitNpUniversalDataSystem(int poolSize)
	{
		__InitNpUniversalDataSystem_FunctionParams* ptr = (__InitNpUniversalDataSystem_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InitNpUniversalDataSystem_NativeFunctionPtr, ptr);
		ptr->poolSize = poolSize;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __InitNpUniversalDataSystem_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int HidePsStoreIcon()
	{
		__HidePsStoreIcon_FunctionParams* ptr = (__HidePsStoreIcon_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__HidePsStoreIcon_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __HidePsStoreIcon_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetUserIdByAccountId(ref string accountId)
	{
		__GetUserIdByAccountId_FunctionParams* ptr = (__GetUserIdByAccountId_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetUserIdByAccountId_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->accountId, accountId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetUserIdByAccountId_NativeFunctionPtr, ptr);
		accountId = FString.ToString(&ptr->accountId);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetUserIdByAccountId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetUserId()
	{
		__GetUserId_FunctionParams* ptr = (__GetUserId_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetUserId_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetUserId_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetUserId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void GetTrophyListWithContextIdAndHandleIdAsync(ref int inputOffset, int length, int context, int handle, in FGetTrophyCallBack? callback)
	{
		__GetTrophyListWithContextIdAndHandleIdAsync_FunctionParams* ptr = (__GetTrophyListWithContextIdAndHandleIdAsync_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTrophyListWithContextIdAndHandleIdAsync_NativeFunctionPtr, ptr);
		ptr->inputOffset = inputOffset;
		ptr->length = length;
		ptr->context = context;
		ptr->handle = handle;
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetTrophyListWithContextIdAndHandleIdAsync_NativeFunctionPtr, ptr);
		inputOffset = ptr->inputOffset;
		UnrealReflectionUtils.DestroyStruct(__GetTrophyListWithContextIdAndHandleIdAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static FTrophyInfoData GetTrophyListWithContextIdAndHandleId(int context, int handle, ref int inputOffset, int length)
	{
		__GetTrophyListWithContextIdAndHandleId_FunctionParams* ptr = (__GetTrophyListWithContextIdAndHandleId_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTrophyListWithContextIdAndHandleId_NativeFunctionPtr, ptr);
		ptr->context = context;
		ptr->handle = handle;
		ptr->inputOffset = inputOffset;
		ptr->length = length;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetTrophyListWithContextIdAndHandleId_NativeFunctionPtr, ptr);
		inputOffset = ptr->inputOffset;
		FTrophyInfoData result = new FTrophyInfoData((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetTrophyListWithContextIdAndHandleId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static FTrophyInfoData GetTrophyList(ref string userId, ref int inputOffset, int length)
	{
		__GetTrophyList_FunctionParams* ptr = (__GetTrophyList_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTrophyList_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		ptr->inputOffset = inputOffset;
		ptr->length = length;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetTrophyList_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		inputOffset = ptr->inputOffset;
		FTrophyInfoData result = new FTrophyInfoData((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetTrophyList_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static TArray<FProductData> GetStoreProductsWithParams(int ServiceLabel, int Offset, int Limit)
	{
		__GetStoreProductsWithParams_FunctionParams* ptr = (__GetStoreProductsWithParams_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStoreProductsWithParams_NativeFunctionPtr, ptr);
		ptr->ServiceLabel = ServiceLabel;
		ptr->Offset = Offset;
		ptr->Limit = Limit;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetStoreProductsWithParams_NativeFunctionPtr, ptr);
		TArray<FProductData> result = new TArray<FProductData>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetStoreProductsWithParams_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static TArray<FProductData> GetStoreProducts()
	{
		__GetStoreProducts_FunctionParams* ptr = (__GetStoreProducts_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStoreProducts_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetStoreProducts_NativeFunctionPtr, ptr);
		TArray<FProductData> result = new TArray<FProductData>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetStoreProducts_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetPlayerIdByPlayerSessionId(ref string playerSessionId)
	{
		__GetPlayerIdByPlayerSessionId_FunctionParams* ptr = (__GetPlayerIdByPlayerSessionId_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPlayerIdByPlayerSessionId_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->playerSessionId, playerSessionId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetPlayerIdByPlayerSessionId_NativeFunctionPtr, ptr);
		playerSessionId = FString.ToString(&ptr->playerSessionId);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetPlayerIdByPlayerSessionId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetOnlineIdByUserId(ref string userId)
	{
		__GetOnlineIdByUserId_FunctionParams* ptr = (__GetOnlineIdByUserId_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetOnlineIdByUserId_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetOnlineIdByUserId_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetOnlineIdByUserId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void GetMessageDialogStateAsync(in FPlayStationGetDialogStatusCallBack? callback)
	{
		__GetMessageDialogStateAsync_FunctionParams* ptr = (__GetMessageDialogStateAsync_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetMessageDialogStateAsync_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetMessageDialogStateAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__GetMessageDialogStateAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int GetIdToken(ref string ClientId, ref string ClientSecret, ref string Scope, ref string IdToken)
	{
		__GetIdToken_FunctionParams* ptr = (__GetIdToken_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetIdToken_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->ClientId, ClientId);
		FString.CopyFrom(&ptr->ClientSecret, ClientSecret);
		FString.CopyFrom(&ptr->Scope, Scope);
		FString.CopyFrom(&ptr->IdToken, IdToken);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetIdToken_NativeFunctionPtr, ptr);
		ClientId = FString.ToString(&ptr->ClientId);
		ClientSecret = FString.ToString(&ptr->ClientSecret);
		Scope = FString.ToString(&ptr->Scope);
		IdToken = FString.ToString(&ptr->IdToken);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetIdToken_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetCountryCodeByUserId(ref string userId)
	{
		__GetCountryCodeByUserId_FunctionParams* ptr = (__GetCountryCodeByUserId_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCountryCodeByUserId_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetCountryCodeByUserId_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetCountryCodeByUserId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void GetCommunicationRestrictionStatusAsync(ref string accountId, in FPlayStationGetCommunicationStatusCallBack? callback)
	{
		__GetCommunicationRestrictionStatusAsync_FunctionParams* ptr = (__GetCommunicationRestrictionStatusAsync_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCommunicationRestrictionStatusAsync_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->accountId, accountId);
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetCommunicationRestrictionStatusAsync_NativeFunctionPtr, ptr);
		accountId = FString.ToString(&ptr->accountId);
		UnrealReflectionUtils.DestroyStruct(__GetCommunicationRestrictionStatusAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static string GetCacheMapElement(string key)
	{
		__GetCacheMapElement_FunctionParams* ptr = (__GetCacheMapElement_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCacheMapElement_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->key, key);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetCacheMapElement_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetCacheMapElement_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void GetBlockUserListAsync(ref int offset, ref int limit, in FPlayStationGetBlockResult? Delegate)
	{
		__GetBlockUserListAsync_FunctionParams* ptr = (__GetBlockUserListAsync_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetBlockUserListAsync_NativeFunctionPtr, ptr);
		ptr->offset = offset;
		ptr->limit = limit;
		FScriptDelegate.NativeCopy((nint)(&ptr->Delegate), Delegate?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetBlockUserListAsync_NativeFunctionPtr, ptr);
		offset = ptr->offset;
		limit = ptr->limit;
		UnrealReflectionUtils.DestroyStruct(__GetBlockUserListAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static FBlockUserData GetBlockUserList(ref int offset, ref int limit)
	{
		__GetBlockUserList_FunctionParams* ptr = (__GetBlockUserList_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetBlockUserList_NativeFunctionPtr, ptr);
		ptr->offset = offset;
		ptr->limit = limit;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetBlockUserList_NativeFunctionPtr, ptr);
		offset = ptr->offset;
		limit = ptr->limit;
		FBlockUserData result = new FBlockUserData((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetBlockUserList_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static int GetAuthCode(ref string ClientId, ref string Scope, ref string AuthCode, ref int IssuerId)
	{
		__GetAuthCode_FunctionParams* ptr = (__GetAuthCode_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAuthCode_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->ClientId, ClientId);
		FString.CopyFrom(&ptr->Scope, Scope);
		FString.CopyFrom(&ptr->AuthCode, AuthCode);
		ptr->IssuerId = IssuerId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAuthCode_NativeFunctionPtr, ptr);
		ClientId = FString.ToString(&ptr->ClientId);
		Scope = FString.ToString(&ptr->Scope);
		AuthCode = FString.ToString(&ptr->AuthCode);
		IssuerId = ptr->IssuerId;
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetAuthCode_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetAccountIdByUserId(ref string userId)
	{
		__GetAccountIdByUserId_FunctionParams* ptr = (__GetAccountIdByUserId_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAccountIdByUserId_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAccountIdByUserId_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetAccountIdByUserId_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static int DestroyUdsHandle(int handle)
	{
		__DestroyUdsHandle_FunctionParams* ptr = (__DestroyUdsHandle_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DestroyUdsHandle_NativeFunctionPtr, ptr);
		ptr->handle = handle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DestroyUdsHandle_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int DestroyUdsEvent(long eventPtr)
	{
		__DestroyUdsEvent_FunctionParams* ptr = (__DestroyUdsEvent_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DestroyUdsEvent_NativeFunctionPtr, ptr);
		ptr->eventPtr = eventPtr;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DestroyUdsEvent_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int DestroyUdsContext(int context)
	{
		__DestroyUdsContext_FunctionParams* ptr = (__DestroyUdsContext_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DestroyUdsContext_NativeFunctionPtr, ptr);
		ptr->context = context;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DestroyUdsContext_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void DestroyTrophyHandleAsync(ref int handle, in FPlayStationDestroyHandleCallBack? callback)
	{
		__DestroyTrophyHandleAsync_FunctionParams* ptr = (__DestroyTrophyHandleAsync_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DestroyTrophyHandleAsync_NativeFunctionPtr, ptr);
		ptr->handle = handle;
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DestroyTrophyHandleAsync_NativeFunctionPtr, ptr);
		handle = ptr->handle;
		UnrealReflectionUtils.DestroyStruct(__DestroyTrophyHandleAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void DestroyTrophyContextAsync(ref int context, in FPlayStationDestroyContextCallBack? callback)
	{
		__DestroyTrophyContextAsync_FunctionParams* ptr = (__DestroyTrophyContextAsync_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DestroyTrophyContextAsync_NativeFunctionPtr, ptr);
		ptr->context = context;
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __DestroyTrophyContextAsync_NativeFunctionPtr, ptr);
		context = ptr->context;
		UnrealReflectionUtils.DestroyStruct(__DestroyTrophyContextAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int CreateUdsHandle(ref int handle)
	{
		__CreateUdsHandle_FunctionParams* ptr = (__CreateUdsHandle_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CreateUdsHandle_NativeFunctionPtr, ptr);
		ptr->handle = handle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CreateUdsHandle_NativeFunctionPtr, ptr);
		handle = ptr->handle;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int CreateUdsEvent(ref string eventName, ref long outEventPtr, ref long outProPtr)
	{
		__CreateUdsEvent_FunctionParams* ptr = (__CreateUdsEvent_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CreateUdsEvent_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->eventName, eventName);
		ptr->outEventPtr = outEventPtr;
		ptr->outProPtr = outProPtr;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CreateUdsEvent_NativeFunctionPtr, ptr);
		eventName = FString.ToString(&ptr->eventName);
		outEventPtr = ptr->outEventPtr;
		outProPtr = ptr->outProPtr;
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__CreateUdsEvent_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int CreateUdsContext(ref string userId, ref int context)
	{
		__CreateUdsContext_FunctionParams* ptr = (__CreateUdsContext_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CreateUdsContext_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		ptr->context = context;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CreateUdsContext_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		context = ptr->context;
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__CreateUdsContext_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void CreateTrophyHandleAsync(in FPlayStationCreateHandleCallBack? callback)
	{
		__CreateTrophyHandleAsync_FunctionParams* ptr = (__CreateTrophyHandleAsync_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CreateTrophyHandleAsync_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CreateTrophyHandleAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__CreateTrophyHandleAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void CreateTrophyContextAsync(string userId, int serviceLabel, string optionsLong, in FPlayStationCreateContextCallBack? callback)
	{
		__CreateTrophyContextAsync_FunctionParams* ptr = (__CreateTrophyContextAsync_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CreateTrophyContextAsync_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		ptr->serviceLabel = serviceLabel;
		FString.CopyFrom(&ptr->optionsLong, optionsLong);
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CreateTrophyContextAsync_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__CreateTrophyContextAsync_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static string CreatePlayerSession(int joinableUserType, ref string playerId)
	{
		__CreatePlayerSession_FunctionParams* ptr = (__CreatePlayerSession_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CreatePlayerSession_NativeFunctionPtr, ptr);
		ptr->joinableUserType = joinableUserType;
		FString.CopyFrom(&ptr->playerId, playerId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CreatePlayerSession_NativeFunctionPtr, ptr);
		playerId = FString.ToString(&ptr->playerId);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__CreatePlayerSession_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static int CloseWebBrowser()
	{
		__CloseWebBrowser_FunctionParams* ptr = (__CloseWebBrowser_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CloseWebBrowser_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CloseWebBrowser_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void ClearJoinSessionHandle()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearJoinSessionHandle_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void ClearJoinSessionDelegate()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearJoinSessionDelegate_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static int CheckUserPremium(ref string userId)
	{
		__CheckUserPremium_FunctionParams* ptr = (__CheckUserPremium_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CheckUserPremium_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->userId, userId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CheckUserPremium_NativeFunctionPtr, ptr);
		userId = FString.ToString(&ptr->userId);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__CheckUserPremium_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static string CheckJoinSession()
	{
		__CheckJoinSession_FunctionParams* ptr = (__CheckJoinSession_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CheckJoinSession_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CheckJoinSession_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__CheckJoinSession_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void AddJoinSessionDelegate(in FJoinSessionCallBack? InDelegate)
	{
		__AddJoinSessionDelegate_FunctionParams* ptr = (__AddJoinSessionDelegate_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddJoinSessionDelegate_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->InDelegate), InDelegate?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddJoinSessionDelegate_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__AddJoinSessionDelegate_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void AddCacheMapElement(string key, string value)
	{
		__AddCacheMapElement_FunctionParams* ptr = (__AddCacheMapElement_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddCacheMapElement_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->key, key);
		FString.CopyFrom(&ptr->value, value);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddCacheMapElement_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__AddCacheMapElement_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int AbortUdsHandle(int handle)
	{
		__AbortUdsHandle_FunctionParams* ptr = (__AbortUdsHandle_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AbortUdsHandle_NativeFunctionPtr, ptr);
		ptr->handle = handle;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AbortUdsHandle_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void AbortTrophyHandleAsync(ref int handle, in FPlayStationAbortHandleCallBack? callback)
	{
		__AbortTrophyHandleAsync_FunctionParams* ptr = (__AbortTrophyHandleAsync_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AbortTrophyHandleAsync_NativeFunctionPtr, ptr);
		ptr->handle = handle;
		FScriptDelegate.NativeCopy((nint)(&ptr->callback), callback?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AbortTrophyHandleAsync_NativeFunctionPtr, ptr);
		handle = ptr->handle;
		UnrealReflectionUtils.DestroyStruct(__AbortTrophyHandleAsync_NativeFunctionPtr, ptr);
	}

	static UKuroStaticPS5Library()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroStaticPS5Library");
	}

	protected UKuroStaticPS5Library(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
